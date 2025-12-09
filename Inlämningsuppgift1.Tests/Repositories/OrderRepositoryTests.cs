using Inlämningsuppgift_1.Domain.Entities;
using Inlämningsuppgift_1.Infrastructure.Repository;
using Inlämningsuppgift_1.Interfaces.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inlämningsuppgift1.Tests.Repositories
{
    public class OrderRepositoryTests
    {
        [Fact]
        public void Create_ShouldAssignIncrementingId()
        {
            IOrderRepository repo = new FakeOrderRepository();

            var order = new Order
            {
                UserId = 1,
                Items = new List<OrderItem>(),
                Total = 10
            };

            var created = repo.Create(order);

            Assert.Equal(1, created.Id);
        }

        [Fact]
        public void Create_ShouldStoreOrder()
        {
            IOrderRepository repo = new FakeOrderRepository();

            var order = new Order
            {
                UserId = 1,
                Items = new List<OrderItem>(),
                Total = 10
            };

            repo.Create(order);

            var fetched = repo.Get(order.Id);

            Assert.NotNull(fetched);
            Assert.Equal(order.Id, fetched.Id);
            Assert.Equal(10, fetched.Total);
        }

        [Fact]
        public void Get_ShouldReturnNull_WhenOrderNotFound()
        {
            IOrderRepository repo = new FakeOrderRepository();

            var result = repo.Get(999);

            Assert.Null(result);
        }
    }
}

public class FakeOrderRepository : IOrderRepository
{
    private readonly List<Order> _orders = new();
    private int _nextId = 1;

    public Order Create(Order order)
    {
        order.Id = _nextId++;
        _orders.Add(order);
        return order;
    }

    public Order? Get(int id) =>
        _orders.FirstOrDefault(o => o.Id == id);
}

