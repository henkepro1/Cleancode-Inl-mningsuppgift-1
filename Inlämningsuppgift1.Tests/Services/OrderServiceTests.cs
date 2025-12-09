using Inlämningsuppgift_1.Domain.Entities;
using Inlämningsuppgift_1.Interfaces.IRepository;
using Inlämningsuppgift_1.Services;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inlämningsuppgift1.Tests.Services
{
    public class OrderServiceTests
    {
        [Fact]
        public void CreateOrder_ShouldPersistOrder()
        {
            var repo = new Mock<IOrderRepository>();

            repo.Setup(r => r.Create(It.IsAny<Order>()))
                .Returns((Order o) => { o.Id = 10; return o; });

            var orderService = new OrderService(repo.Object);

            var order = orderService.CreateOrder(1,
            new List<OrderItem> { 
                new OrderItem 
                { 
                    ProductId = 5, Quantity = 1, 
                    UnitPrice = 10 
                } },
            10);

            Assert.Equal(10, order.Id);
            Assert.Equal(1, order.UserId);
            Assert.Single(order.Items);
            repo.Verify(r => r.Create(It.IsAny<Order>()), Times.Once);
        }

        [Fact]
        public void GetOrder_ShouldReturnNull_WhenNotFound()
        {
            var repo = new Mock<IOrderRepository>();
            repo.Setup(r => r.Get(99)).Returns((Order) null);

            var orderService = new OrderService(repo.Object);

            var result = orderService.GetOrder(99);

            Assert.Null(result);
        }

        [Fact]
        public void GetOrder_ShouldReturnOrder_WhenFound()
        {
            var repo = new Mock<IOrderRepository>();
            repo.Setup(r => r.Get(10)).Returns(new Order { Id = 10 });

            var orderService = new OrderService(repo.Object);

            var result = orderService.GetOrder(10);

            Assert.NotNull(result);
            Assert.Equal(10, result.Id);
        }
    }
}
