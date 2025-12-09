using Inlämningsuppgift_1.Domain.Entities;

namespace Inlämningsuppgift_1.Interfaces.IRepository
{
    public interface ICartRepository
    {
        IEnumerable<CartItem> GetCartForUser(int userId);
        void AddItem(int userId, CartItem item);
        void UpdateItem(int userId, CartItem item);
        void RemoveItem(int userId, int productId);
        void ClearCart(int userId);
    }

}
