using MassTransit;
using Microsoft.Extensions.Logging;
using Ordering.Domain.Events;

namespace Ordering.Infrastructure.Consumer
{
    //order event consumer to handle OrderCreatedEvent
    public class OrderEventConsumer : IConsumer<OrderCreatedEvent>
    {
        private readonly ILogger<OrderEventConsumer> _logger;   
        public OrderEventConsumer(ILogger<OrderEventConsumer> logger)
        {
            _logger = logger;   
        }
        public Task Consume(ConsumeContext<OrderCreatedEvent> context)
         {
            _logger.LogInformation("Consuming OrderCreatedEvent");
            var order = context.Message.order ;
            _logger.LogInformation("Order Created Event Consumed: OrderId={OrderId}, CustomerId={CustomerId}, TotalAmount={TotalAmount}",
                order.Id, order.CustomerId, order.TotalAmount);
            //additional processing like sending email, updating read models, etc.
            return Task.CompletedTask;

        }
    }

}
