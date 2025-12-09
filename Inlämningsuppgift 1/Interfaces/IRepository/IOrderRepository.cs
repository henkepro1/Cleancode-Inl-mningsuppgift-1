using Inlämningsuppgift_1.Domain.Entities;

namespace Inlämningsuppgift_1.Interfaces.IRepository
{
    public interface IOrderRepository
    {
        Order Create(Order order);
        Order Get(int id);
    }

}
