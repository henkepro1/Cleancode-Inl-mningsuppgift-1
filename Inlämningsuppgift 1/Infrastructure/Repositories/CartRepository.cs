using Inlämningsuppgift_1.Domain.Entities;
using Inlämningsuppgift_1.Interfaces.IRepository;

namespace Inlämningsuppgift_1.Infrastructure.Repository
{
    public class CartRepository : ICartRepository
    {
        private readonly Dictionary<int, List<CartItem>> _carts = new();

        public IEnumerable<CartItem> GetCartForUser(int userId)
        {
            if(!_carts.ContainsKey(userId))
                return Enumerable.Empty<CartItem>();

            return _carts[userId];
        }

        public void AddItem(int userId, CartItem item)
        {
            if(!_carts.ContainsKey(userId))
                _carts[userId] = new List<CartItem>();

            var existing = _carts[userId]
                .FirstOrDefault(ci => ci.ProductId == item.ProductId);

            if(existing == null)
                _carts[userId].Add(item);
            else
                existing.Quantity += item.Quantity;
        }

        public void UpdateItem(int userId, CartItem item)
        {
            if(!_carts.ContainsKey(userId)) return;

            var existing = _carts[userId]
                .FirstOrDefault(ci => ci.ProductId == item.ProductId);

            if(existing != null)
                existing.Quantity = item.Quantity;
        }

        public void RemoveItem(int userId, int productId)
        {
            if(!_carts.ContainsKey(userId)) return;

            var existing = _carts[userId]
                .FirstOrDefault(ci => ci.ProductId == productId);

            if(existing != null)
                _carts[userId].Remove(existing);
        }

        public void ClearCart(int userId)
        {
            if(_carts.ContainsKey(userId))
                _carts[userId].Clear();
        }
    }
}
