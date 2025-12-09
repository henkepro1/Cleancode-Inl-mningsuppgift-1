using Inlämningsuppgift_1.Domain.Entities;
using Inlämningsuppgift_1.Interfaces.IRepository;
using Inlämningsuppgift_1.Interfaces.IServices;

namespace Inlämningsuppgift_1.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepo;
        public ProductService(IProductRepository productRepo)
        {
            _productRepo = productRepo;
        }

        public IEnumerable<Product> GetAll() => _productRepo.GetAll();
        public Product? GetById(int id) => _productRepo.GetById(id);
        public IEnumerable<Product> Search(string query)
        {
            var products = _productRepo.GetAll();

            if(string.IsNullOrWhiteSpace(query))
                return products;

            query = query.ToLowerInvariant();

            return products.Where(p =>
                p.Name.ToLower().Contains(query) ||
                p.Price.ToString().Contains(query));
        }

        public Product Create(string name, decimal price, int stock)
        {
            var product = new Product
            {
                Name = name,
                Price = price,
                Stock = stock
            };

            _productRepo.Add(product);
            return product;
        }

        public bool ChangeStock(int id, int delta)
        {
            var product = _productRepo.GetById(id);
            if(product == null) return false;

            product.Stock += delta;
            _productRepo.Update(product);
            return true;
        }

        public void UpdateProduct(Product product)
        {
            var existing = GetById(product.Id);
            if (existing == null) return;
            existing.Name = product.Name;
            existing.Price = product.Price;
            existing.Stock = product.Stock;
        }
    }
}
