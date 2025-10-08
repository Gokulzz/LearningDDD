using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ordering.Domain.Abstractions;
using Ordering.Domain.Enums;

namespace Ordering.Domain.Models
{
    public class Order : Aggregate<Guid>
    {
        public Guid CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderStatus Status { get; set; }=  OrderStatus.Pending;   
        public List<OrderItem> Items { get; set; } = new();
        public decimal TotalAmount
        {
            get
            {
                return Items.Sum(i => i.Quantity * i.Price);
            }
            private set
            {
            }
        }
        public static Order Create(Guid customerId, List<(Guid ProductId, string ProductName, int Quantity, decimal Price)> items)
        {
            var order = new Order
            {
                Id = Guid.NewGuid(),
                CustomerId = customerId,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending
            };

            // Map DTO-like tuples into domain OrderItems, attaching OrderId
            order.Items = items.Select(i =>
                new OrderItem(order.Id, i.ProductId, i.ProductName, i.Quantity, i.Price)
            ).ToList();

            // Add domain event
            order.AddDomainEvent(new Events.OrderCreatedEvent(order));

            return order;
        }


    }
}
