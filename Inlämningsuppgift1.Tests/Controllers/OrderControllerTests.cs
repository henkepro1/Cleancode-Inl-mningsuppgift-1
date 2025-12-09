using Inlämningsuppgift_1.Controllers;
using Inlämningsuppgift_1.Domain.Entities;
using Inlämningsuppgift_1.Infrastructure.DTO.Response;
using Inlämningsuppgift_1.Interfaces.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Inlämningsuppgift1.Tests.Controllers
{
    public class OrderControllerTests
    {
        [Fact]
        public void CreateOrder_ShouldReturnBadRequest_WhenCartEmpty()
        {
            var orderMock = new Mock<IOrderService>();
            var cartMock = new Mock<ICartService>();
            var productMock = new Mock<IProductService>();

            var controller = new OrderController(orderMock.Object, cartMock.Object, productMock.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { Items = { ["User"] = new User { Id = 1 } } }
            };

            cartMock.Setup(c => c.GetCartForUser(1)).Returns(new List<CartItem>());

            Assert.IsType<BadRequestObjectResult>(controller.CreateOrder());
        }

        [Fact]
        public void CreateOrder_ShouldReturnBadRequest_WhenProductMissing()
        {
            var orderMock = new Mock<IOrderService>();
            var cartMock = new Mock<ICartService>();
            var productMock = new Mock<IProductService>();

            var controller = new OrderController(orderMock.Object, cartMock.Object, productMock.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { Items = { ["User"] = new User { Id = 1 } } }
            };

            cartMock.Setup(c => c.GetCartForUser(1))
                    .Returns(new List<CartItem> { new CartItem { ProductId = 5, Quantity = 1 } });

            productMock.Setup(p => p.GetById(5)).Returns((Product) null);

            Assert.IsType<BadRequestObjectResult>(controller.CreateOrder());
        }

        [Fact]
        public void CreateOrder_ShouldReturnOk_WhenSuccessful()
        {
            var orderMock = new Mock<IOrderService>();
            var cartMock = new Mock<ICartService>();
            var productMock = new Mock<IProductService>();

            var controller = new OrderController(orderMock.Object, cartMock.Object, productMock.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { Items = { ["User"] = new User { Id = 1 } } }
            };

            cartMock.Setup(c => c.GetCartForUser(1))
                    .Returns(new List<CartItem> { new CartItem { ProductId = 5, Quantity = 2 } });

            productMock.Setup(p => p.GetById(5))
                       .Returns(new Product { Id = 5, Name = "Pen", Price = 10, Stock = 10 });

            orderMock.Setup(o => o.CreateOrder(1, It.IsAny<List<OrderItem>>(), 20))
                     .Returns(new Order { Id = 999, UserId = 1, Total = 20 });

            var result = Assert.IsType<OkObjectResult>(controller.CreateOrder());
            var response = Assert.IsType<OrderResponse>(result.Value);

            Assert.Equal(999, response.Id);
            Assert.Equal(20, response.Total);
        }

        [Fact]
        public void GetOrder_ShouldReturnForbidden_WhenNotOwner()
        {
            var orderMock = new Mock<IOrderService>();
            var cartMock = new Mock<ICartService>();
            var productMock = new Mock<IProductService>();

            var controller = new OrderController(orderMock.Object, cartMock.Object, productMock.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { Items = { ["User"] = new User { Id = 1 } } }
            };

            orderMock.Setup(o => o.GetOrder(10))
                     .Returns(new Order { Id = 10, UserId = 2 });

            Assert.IsType<ForbidResult>(controller.GetOrder(10));
        }
    }
}
