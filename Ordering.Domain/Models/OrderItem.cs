using Ordering.Domain.Abstractions;

namespace Ordering.Domain.Models
{
    public class OrderItem : Entity<Guid>   
    {
        public Guid OrderId { get; set; }   
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        // Constructor to initialize an OrderItem
        public OrderItem(Guid OrderId,Guid ProductId, string ProductName, int Quantity, decimal Price)
        {
            Id = Guid.NewGuid();
            this.OrderId = OrderId;
            this.ProductId = ProductId;
            this.ProductName = ProductName;
            this.Quantity = Quantity;
            this.Price = Price;

        }
       

    }
}
