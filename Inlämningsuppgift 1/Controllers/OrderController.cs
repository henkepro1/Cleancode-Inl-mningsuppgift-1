using Inlämningsuppgift_1.Domain.Entities;
using Inlämningsuppgift_1.Infrastructure;
using Inlämningsuppgift_1.Infrastructure.DTO.Response;
using Inlämningsuppgift_1.Interfaces.IServices;
using Inlämningsuppgift_1.Services;
using Microsoft.AspNetCore.Mvc;

namespace Inlämningsuppgift_1.Controllers
{
    [AuthorizeUser]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ICartService _cartService;
        private readonly IProductService _productService;

        public OrderController(IOrderService orderService, ICartService cartService, IProductService productService)
        {
            _orderService = orderService;
            _cartService = cartService;
            _productService = productService;
        }

        [HttpPost("create")]
        public IActionResult CreateOrder()
        {
            var user = HttpContext.Items["User"] as User;

            var cart = _cartService.GetCartForUser(user.Id).ToList();
            if(!cart.Any()) return BadRequest("Cart is empty");

            var items = new List<OrderItem>();
            decimal total = 0;

            foreach(var ci in cart)
            {
                var product = _productService.GetById(ci.ProductId);
                if(product == null) return BadRequest($"Product {ci.ProductId} missing.");
                if(product.Stock < ci.Quantity) return BadRequest($"Not enough stock for {product.Name}.");

                product.Stock -= ci.Quantity;
                _productService.ChangeStock(product.Id, -ci.Quantity);

                items.Add(new OrderItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Quantity = ci.Quantity,
                    UnitPrice = product.Price
                });

                total += product.Price * ci.Quantity;
            }

            var order = _orderService.CreateOrder(user.Id, items, total);

            _cartService.ClearCart(user.Id);

            return Ok(new OrderResponse { Id = order.Id, Total = total });
        }

        [HttpGet("{orderId}")]
        public IActionResult GetOrder(int orderId)
        {
            var user = HttpContext.Items["User"] as User;

            var order = _orderService.GetOrder(orderId);
            if(order == null) return NotFound();
            if(order.UserId != user.Id) return Forbid();

            return Ok(order);
        }
    }
}
