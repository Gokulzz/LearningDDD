using System.Text.Json;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Ordering.Infrastructure.Data;


namespace Ordering.Infrastructure.Messaging
{
    public class OutboxProcessor : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<OutboxProcessor> _logger;
        public OutboxProcessor(IServiceProvider serviceProvider, ILogger<OutboxProcessor> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;   
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                //This method runs in the background and processes outbox messages 
                while (!stoppingToken.IsCancellationRequested)
                {
                    var services = _serviceProvider.CreateScope();
                    var dbContext = services.ServiceProvider.GetRequiredService<OrderDbContext>();
                    var publishEndpoint = services.ServiceProvider.GetRequiredService<IPublishEndpoint>();
                    var messages = dbContext.OutboxMessages
                        .Where(msg => !msg.Processed)
                        .OrderBy(msg => msg.OccurredOn)
                        .Take(20) //process 20 messages at a time
                        .ToList();
                    foreach (var message in messages)
                    {
                        var type = Type.GetType(message.Type);
                        if (type == null)
                        {
                            //log and skip
                            continue;
                        }
                        var domainEvent = JsonSerializer.Deserialize(message.Content, type);
                        if (domainEvent == null)
                        {
                            //log and skip
                            continue;
                        }
                        //retry policy
                       
                        //publish the event using MassTransit
                        await  publishEndpoint.Publish(domainEvent, domainEvent.GetType(), stoppingToken);
                        _logger.LogInformation("Message published to rabbitmq");
                        //mark the message as processed
                        message.Processed = true;
                        message.ProcessedOn = DateTime.Now;
                    }
                    await dbContext.SaveChangesAsync(stoppingToken);
                    //wait for a short interval before next processing
                    //poll every 5 seconds
                    await Task.Delay(5000, stoppingToken);
                    

                }
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing outbox messages.");
            }   
        }
    }
}
