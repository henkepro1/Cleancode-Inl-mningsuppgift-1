using Inlämningsuppgift_1.Domain.Entities;

namespace Inlämningsuppgift_1.Interfaces.IServices
{
    public interface ICartService
    {
        IEnumerable<CartItem> GetCartForUser(int userId);
        void AddToCart(int userId, int productId, int quantity);
        void RemoveFromCart(int userId, int productId);
        void ClearCart(int userId);
    }

}
