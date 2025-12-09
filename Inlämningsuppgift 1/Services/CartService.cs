using Inlämningsuppgift_1.Domain.Entities;
using Inlämningsuppgift_1.Interfaces.IRepository;
using Inlämningsuppgift_1.Interfaces.IServices;

namespace Inlämningsuppgift_1.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepo;

        public CartService(ICartRepository cartRepo)
        {
            _cartRepo = cartRepo;
        }

        public void AddToCart(int userId, int productId, int quantity)
        {
            var item = new CartItem
            {
                ProductId = productId,
                Quantity = quantity
            };

            _cartRepo.AddItem(userId, item);
        }

        public IEnumerable<CartItem> GetCartForUser(int userId)
        {
            return _cartRepo.GetCartForUser(userId);
        }

        public void RemoveFromCart(int userId, int productId)
        {
            _cartRepo.RemoveItem(userId, productId);
        }

        public void ClearCart(int userId)
        {
            _cartRepo.ClearCart(userId);
        }
    }
}
