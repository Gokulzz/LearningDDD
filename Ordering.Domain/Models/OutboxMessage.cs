

namespace Ordering.Domain.Models
{
    public class OutboxMessage
    {
        public Guid Id { get; set; }
        public DateTime OccurredOn { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public bool Processed { get; set; }
        public DateTime? ProcessedOn { get; set; }
    }

}
