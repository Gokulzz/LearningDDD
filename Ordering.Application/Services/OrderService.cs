using Ordering.Domain.Models;
using Ordering.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ordering.Application.Services
{
    public class OrderService
    {
        private readonly OrderDbContext _db;

        public OrderService(OrderDbContext db)
        {
            _db = db;
        }

        public async Task<Order> CreateOrderAsync(Guid customerId, List<OrderItemDto> items, CancellationToken cancellationToken = default)
        {
            // Map DTOs to domain entities
            // Pass DTOs as tuples into the domain factory
            var order = Order.Create(
                customerId,
                items.Select(i => (i.ProductId, i.ProductName, i.Quantity, i.Price)).ToList()
            );


            _db.Orders.Add(order);
            await _db.SaveChangesAsync(cancellationToken);

            return order;
        }

        public async Task<Order?> GetOrderByIdAsync(Guid orderId, CancellationToken cancellationToken = default)
        {
            return await _db.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);
        }
    }

    // Simple DTO for items
    public record OrderItemDto(Guid ProductId, string ProductName, int Quantity, decimal Price);
}
