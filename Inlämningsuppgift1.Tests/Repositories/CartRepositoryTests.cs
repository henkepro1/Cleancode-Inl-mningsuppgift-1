using Inlämningsuppgift_1.Domain;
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
    public class CartRepositoryTests
    {
        [Fact]
        public void AddItem_ShouldAddNewItem_WhenNotExisting()
        {
            ICartRepository repo = new FakeCartRepository();

            repo.AddItem(1, new CartItem { ProductId = 5, Quantity = 1 });

            var cart = repo.GetCartForUser(1).ToList();

            Assert.Single(cart);
            Assert.Equal(5, cart[0].ProductId);
        }

        [Fact]
        public void AddItem_ShouldIncreaseQuantity_WhenItemExists()
        {
            ICartRepository repo = new FakeCartRepository();

            repo.AddItem(1, new CartItem { ProductId = 5, Quantity = 1 });
            repo.AddItem(1, new CartItem { ProductId = 5, Quantity = 3 });

            var cart = repo.GetCartForUser(1).ToList();

            Assert.Single(cart);
            Assert.Equal(4, cart[0].Quantity);
        }

        [Fact]
        public void GetCartForUser_ShouldReturnEmpty_WhenNone()
        {
            ICartRepository repo = new FakeCartRepository();

            var cart = repo.GetCartForUser(99);

            Assert.Empty(cart);
        }

        [Fact]
        public void UpdateItem_ShouldChangeQuantity_WhenItemExists()
        {
            ICartRepository repo = new FakeCartRepository();
            repo.AddItem(1, new CartItem { ProductId = 10, Quantity = 2 });

            repo.UpdateItem(1, new CartItem { ProductId = 10, Quantity = 9 });

            var updated = repo.GetCartForUser(1).First();

            Assert.Equal(9, updated.Quantity);
        }

        [Fact]
        public void RemoveItem_ShouldDeleteSpecificItem()
        {
            ICartRepository repo = new FakeCartRepository();
            repo.AddItem(1, new CartItem { ProductId = 10, Quantity = 2 });

            repo.RemoveItem(1, 10);

            Assert.Empty(repo.GetCartForUser(1));
        }

        [Fact]
        public void ClearCart_ShouldRemoveAllItems()
        {
            ICartRepository repo = new FakeCartRepository();
            repo.AddItem(1, new CartItem { ProductId = 10, Quantity = 2 });
            repo.AddItem(1, new CartItem { ProductId = 20, Quantity = 2 });

            repo.ClearCart(1);

            Assert.Empty(repo.GetCartForUser(1));
        }
    }

}

public class FakeCartRepository : ICartRepository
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