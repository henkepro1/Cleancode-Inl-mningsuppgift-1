using Inlämningsuppgift_1.Domain.Entities;
using Inlämningsuppgift_1.Interfaces.IRepository;
using Inlämningsuppgift_1.Interfaces.IServices;

namespace Inlämningsuppgift_1.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        public OrderService(IOrderRepository orderRepo)
        {
            _orderRepo = orderRepo;
        }

        public Order CreateOrder(int userId, List<OrderItem> items, decimal total)
        {
            var order = new Order
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                Items = items,
                Total = total
            };

            return _orderRepo.Create(order);
        }

        public Order? GetOrder(int orderId)
        {
            return _orderRepo.Get(orderId);
        }
    }
}