using Inlämningsuppgift_1.Controllers;
using Inlämningsuppgift_1.Domain.Entities;
using Inlämningsuppgift_1.Infrastructure.DTO.Request;
using Inlämningsuppgift_1.Infrastructure.DTO.Response;
using Inlämningsuppgift_1.Interfaces.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Inlämningsuppgift1.Tests.Controllers
{
    public class CartControllerTests
    {
        [Fact]
        public void AddItem_ShouldReturnBadRequest_WhenQuantityInvalid()
        {
            var cartMock = new Mock<ICartService>();
            var productMock = new Mock<IProductService>();

            var controller = new CartController(cartMock.Object, productMock.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { Items = { ["User"] = new User { Id = 1 } } }
            };

            var req = new AddItemRequest { ProductId = 1, Quantity = 0 };

            Assert.IsType<BadRequestObjectResult>(controller.AddItem(req));
        }

        [Fact]
        public void AddItem_ShouldCallService_WhenValid()
        {
            var cartMock = new Mock<ICartService>();
            var productMock = new Mock<IProductService>();

            var controller = new CartController(cartMock.Object, productMock.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { Items = { ["User"] = new User { Id = 1 } } }
            };

            var req = new AddItemRequest { ProductId = 1, Quantity = 2 };

            controller.AddItem(req);

            cartMock.Verify(c => c.AddToCart(1, 1, 2), Times.Once);
        }

        [Fact]
        public void GetCart_ShouldReturnDetailedCart()
        {
            var cartMock = new Mock<ICartService>();
            var productMock = new Mock<IProductService>();

            var controller = new CartController(cartMock.Object, productMock.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { Items = { ["User"] = new User { Id = 1 } } }
            };

            cartMock.Setup(c => c.GetCartForUser(1))
                    .Returns(new List<CartItem> { new CartItem { ProductId = 5, Quantity = 3 } });

            productMock.Setup(p => p.GetById(5))
                       .Returns(new Product { Id = 5, Name = "Pistol", Price = 10 });

            var result = Assert.IsType<OkObjectResult>(controller.GetCart());
            var response = Assert.IsType<CartResponse>(result.Value);

            Assert.Single(response.Items);
            Assert.Equal(5, response.Items[0].ProductId);
            Assert.Equal("Pistol", response.Items[0].ProductName);
            Assert.Equal(3, response.Items[0].Quantity);
            Assert.Equal(10, response.Items[0].UnitPrice);
        }

        [Fact]
        public void RemoveItem_ShouldCallService()
        {
            var cartMock = new Mock<ICartService>();
            var productMock = new Mock<IProductService>();

            var controller = new CartController(cartMock.Object, productMock.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { Items = { ["User"] = new User { Id = 1 } } }
            };

            controller.RemoveItem(5);

            cartMock.Verify(c => c.RemoveFromCart(1, 5), Times.Once);
        }
    }
}
