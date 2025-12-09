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
    public class ProductRepositoryTests
    {
        [Fact]
        public void GetById_ShouldReturnProduct_WhenExists()
        {
            IProductRepository repo = new FakeProductRepository();

            var product = repo.GetById(1);

            Assert.NotNull(product);
            Assert.Equal(1, product.Id);
        }

        [Fact]
        public void GetById_ShouldReturnNull_WhenMissing()
        {
            IProductRepository repo = new FakeProductRepository();

            var product = repo.GetById(999);

            Assert.Null(product);
        }

        [Fact]
        public void Add_ShouldAssignIncrementingId()
        {
            IProductRepository repo = new FakeProductRepository();

            var newProduct = new Product
            {
                Name = "lampa",
                Price = 99,
                Stock = 5
            };

            repo.Add(newProduct);

            Assert.True(newProduct.Id > 3);
        }

        [Fact]
        public void Update_ShouldModifyExistingProduct()
        {
            IProductRepository repo = new FakeProductRepository();

            var product = repo.GetById(1)!;
            product.Name = "banan";
            product.Stock = 123;

            repo.Update(product);

            var updated = repo.GetById(1);

            Assert.Equal("banan", updated!.Name);
            Assert.Equal(123, updated.Stock);
        }

        [Fact]
        public void GetAll_ShouldReturnInitialProducts()
        {
            IProductRepository repo = new FakeProductRepository();

            var all = repo.GetAll().ToList();

            Assert.True(all.Count >= 3);
        }
    }
}

public class FakeProductRepository : IProductRepository
{
    private readonly List<Product> _products = new()
        {
            new Product { Id = 1, Name = "Pen", Price = 1.5m, Stock = 100 },
            new Product { Id = 2, Name = "Notebook", Price = 3.0m, Stock = 50 },
            new Product { Id = 3, Name = "Mug", Price = 6.0m, Stock = 20 }
        };

    public IEnumerable<Product> GetAll() => _products;

    public Product? GetById(int id) =>
        _products.FirstOrDefault(p => p.Id == id);

    public void Add(Product product)
    {
        var nextId = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
        product.Id = nextId;
        _products.Add(product);
    }

    public void Update(Product product)
    {
        var existing = GetById(product.Id);
        if(existing == null) return;

        existing.Name = product.Name;
        existing.Price = product.Price;
        existing.Stock = product.Stock;
    }
}
