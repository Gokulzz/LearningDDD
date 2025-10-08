namespace Ordering.Application
{
    public class OrderCreatedIntegrationEvent
    {
        public Guid OrderId { get; set; }
        public Guid CustomerId { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
