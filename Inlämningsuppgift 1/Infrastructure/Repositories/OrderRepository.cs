using Inlämningsuppgift_1.Domain.Entities;
using Inlämningsuppgift_1.Interfaces.IRepository;

namespace Inlämningsuppgift_1.Infrastructure.Repository
{
    public class OrderRepository : IOrderRepository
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
}
