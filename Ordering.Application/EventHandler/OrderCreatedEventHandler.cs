using System.Text.Json;
using MediatR;
using Microsoft.Extensions.Logging;
using Ordering.Domain.Events;
using Ordering.Domain.Models;
using Ordering.Infrastructure.Data;

namespace Ordering.Application.EventHandler
{
    public class OrderCreatedEventHandler(OrderDbContext dbContext, ILogger<OrderCreatedEventHandler> logger) : INotificationHandler<OrderCreatedEvent> 
    {
        public async Task Handle(OrderCreatedEvent notification, CancellationToken cancellationToken)
        {
            //raise an integration event and save to outbox table
            var integrationEvent = new OrderCreatedIntegrationEvent()
            {
                OrderId = notification.order.Id,
                CustomerId = notification.order.CustomerId,
                CreatedOn = DateTime.Now,
            };
            logger.LogInformation("Adding the integration event to outbox table for OrderId: {OrderId}", notification.order.Id);
            var outboxMessage = new OutboxMessage
            {
                Id = Guid.NewGuid(),
                OccurredOn = DateTime.Now,
                Type = integrationEvent.GetType().AssemblyQualifiedName ?? string.Empty,
                Content =JsonSerializer.Serialize(integrationEvent, integrationEvent.GetType())
            };
            await dbContext.OutboxMessages.AddAsync(outboxMessage, cancellationToken);
            logger.LogInformation("Integration event added to outbox table for OrderId: {OrderId}", notification.order.Id);
        }
    }
}
