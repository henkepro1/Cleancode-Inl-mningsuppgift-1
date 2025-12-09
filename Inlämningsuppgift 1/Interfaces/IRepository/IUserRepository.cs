using Inlämningsuppgift_1.Domain.Entities;

namespace Inlämningsuppgift_1.Interfaces.IRepository
{
    public interface IUserRepository
    {
        User? GetById(int id);
        User GetByUsername(string username);
        void Add(User user);
        IEnumerable<User> GetAll();
    }

}
