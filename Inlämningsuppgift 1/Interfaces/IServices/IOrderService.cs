using Inlämningsuppgift_1.Domain.Entities;

namespace Inlämningsuppgift_1.Interfaces.IServices
{
    public interface IOrderService
    {
        Order CreateOrder(int userId, List<OrderItem> items, decimal total);
        Order GetOrder(int orderId);
    }

}
