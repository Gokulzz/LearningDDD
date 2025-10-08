using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Ordering.Domain.Abstractions;
using Ordering.Domain.Models;

namespace Ordering.Infrastructure.Data
{
    public class OrderDbContext : DbContext 
    {
        public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
        {
        }
        //override SaveChangesAsync to handle domain events and outbox messages
        public  override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            //collect all domain events before saving changes
            var domainEvent = ChangeTracker.Entries<IAggregate>()
                .Select(e => e.Entity)
                .Where(e => e.DomainEvents.Any())
                .SelectMany(e => e.ClearDomainEvents())
                .ToList();
            foreach(var events in domainEvent)
            {
                var outboxMessage = new OutboxMessage
                {
                    Id = Guid.NewGuid(),
                    OccurredOn = DateTime.Now,
                    Type = events.GetType().AssemblyQualifiedName ?? string.Empty,
                    Content = JsonSerializer.Serialize(events, events.GetType())
                };
                await OutboxMessages.AddAsync(outboxMessage, cancellationToken);
            }
            //save everything in one single transaction(Orders, OrderItems, OutboxMessages) 
            return await base.SaveChangesAsync(cancellationToken);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Order>(o =>
            {
                o.HasKey(x => x.Id);
                o.Property(x => x.CustomerId).IsRequired();
                o.Property(x => x.OrderDate).IsRequired();
                o.Property(x => x.Status).IsRequired();
                o.Property(x => x.TotalAmount).HasColumnType("decimal(18,2)").IsRequired();
                o.HasMany(x=>x.Items).WithOne().HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);

            });
            modelBuilder.Entity<OrderItem>(oi =>
            {
                oi.HasKey(x => x.Id);
                oi.Property(x => x.ProductId).IsRequired();
                oi.Property(x => x.ProductName).IsRequired().HasMaxLength(200);
                oi.Property(x => x.Quantity).IsRequired();
                oi.Property(x => x.Price).HasColumnType("decimal(18,2)").IsRequired();
            });
            modelBuilder.Entity<OutboxMessage>(o =>
            {
                o.HasKey(x => x.Id);
                o.Property(x => x.Type).IsRequired().HasMaxLength(500);
                o.Property(x => x.Content).IsRequired();
                o.Property(x => x.Processed).HasDefaultValue(false);
            });

        }
        public DbSet<Order> Orders { get; set; }    
        public DbSet<OrderItem> OrderItems { get; set; }    
        public DbSet<OutboxMessage> OutboxMessages { get; set; }
        }
}
