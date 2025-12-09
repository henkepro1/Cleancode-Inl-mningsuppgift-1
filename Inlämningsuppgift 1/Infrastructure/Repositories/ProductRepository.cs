using Inlämningsuppgift_1.Domain.Entities;
using Inlämningsuppgift_1.Interfaces.IRepository;

namespace Inlämningsuppgift_1.Infrastructure.Repository
{
    public class ProductRepository : IProductRepository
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
}
