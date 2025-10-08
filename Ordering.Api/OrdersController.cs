using Microsoft.AspNetCore.Mvc;
using Ordering.Application.Services;

namespace Ordering.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _orderService;
        public OrdersController(OrderService orderService)
        {
            _orderService = orderService;
        }
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request, CancellationToken cancellationToken)
        {
            var order = await _orderService.CreateOrderAsync(request.CustomerId, request.Items, cancellationToken);

            var response = new OrderResponse(
                order.Id,
                order.CustomerId,
                order.OrderDate,
                order.TotalAmount,
                order.Status.ToString(),
                order.Items.Select(i => new OrderItemResponse(i.ProductId, i.ProductName, i.Quantity, i.Price)).ToList()
            );

            return CreatedAtAction(
                nameof(GetOrderById),
                new { orderId = order.Id },
                response
            );
        }


        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrderById(Guid orderId, CancellationToken cancellationToken)
        {
            var order = await _orderService.GetOrderByIdAsync(orderId, cancellationToken);
            if (order == null) return NotFound();

            var response = new OrderResponse(
                order.Id,
                order.CustomerId,
                order.OrderDate,
                order.TotalAmount,
                order.Status.ToString(),
                order.Items.Select(i => new OrderItemResponse(i.ProductId, i.ProductName, i.Quantity, i.Price)).ToList()
            );

            return Ok(response);
        }

        public record CreateOrderRequest
        {
            public Guid CustomerId { get; set; }
            public List<OrderItemDto> Items { get; set; } = new();
        }
        public record OrderResponse(Guid Id, Guid CustomerId, DateTime OrderDate, decimal TotalAmount, string Status, List<OrderItemResponse> Items);

        public record OrderItemResponse(Guid ProductId, string ProductName, int Quantity, decimal Price);

    }
}
