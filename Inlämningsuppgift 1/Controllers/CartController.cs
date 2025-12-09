using Inlämningsuppgift_1.Domain.Entities;
using Inlämningsuppgift_1.Infrastructure;
using Inlämningsuppgift_1.Infrastructure.DTO.Request;
using Inlämningsuppgift_1.Infrastructure.DTO.Response;
using Inlämningsuppgift_1.Interfaces.IServices;
using Inlämningsuppgift_1.Services;
using Microsoft.AspNetCore.Mvc;

namespace Inlämningsuppgift_1.Controllers
{
    [AuthorizeUser]
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        private readonly IProductService _productService;

        public CartController(ICartService cartService, IProductService productService)
        {
            _cartService = cartService;
            _productService = productService;
        }

        [HttpPost("add")]
        public IActionResult AddItem([FromBody] AddItemRequest req)
        {
            var user = HttpContext.Items["User"] as User;

            if(req.Quantity <= 0) return BadRequest("Quantity must be > 0");

            _cartService.AddToCart(user.Id, req.ProductId, req.Quantity);

            return Ok();
        }

        [HttpGet("me")]
        public IActionResult GetCart()
        {
            var user = HttpContext.Items["User"] as User;

            var cartItems = _cartService.GetCartForUser(user.Id);
            var response = new CartResponse();

            foreach(var ci in cartItems)
            {
                var product = _productService.GetById(ci.ProductId);

                response.Items.Add(new CartItemResponse
                {
                    ProductId = ci.ProductId,
                    ProductName = product?.Name,
                    Quantity = ci.Quantity,
                    UnitPrice = product?.Price
                });
            }

            return Ok(response);
        }

        [HttpPost("remove")]
        public IActionResult RemoveItem([FromQuery] int productId)
        {
            var user = HttpContext.Items["User"] as User;

            _cartService.RemoveFromCart(user.Id, productId);

            return Ok();
        }

        [HttpPost("clear")]
        public IActionResult ClearCart()
        {
            var user = HttpContext.Items["User"] as User;

            _cartService.ClearCart(user.Id);

            return Ok();
        }
    }
}
