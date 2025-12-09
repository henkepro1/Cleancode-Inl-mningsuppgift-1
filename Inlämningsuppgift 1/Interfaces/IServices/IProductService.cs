using Inlämningsuppgift_1.Domain.Entities;

namespace Inlämningsuppgift_1.Interfaces.IServices
{
    public interface IProductService
    {
        IEnumerable<Product> GetAll();
        Product GetById(int id);
        IEnumerable<Product> Search(string query);
        Product Create(string name, decimal price, int stock);
        bool ChangeStock(int id, int delta);
    }

}
