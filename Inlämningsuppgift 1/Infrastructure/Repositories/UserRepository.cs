using Inlämningsuppgift_1.Domain.Entities;
using Inlämningsuppgift_1.Interfaces.IRepository;

namespace Inlämningsuppgift_1.Infrastructure.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly List<User> _users = new()
        {
            new User { Id = 1, Username = "alice", Password = "password", Email = "alice@example.com" },
            new User { Id = 2, Username = "bob", Password = "password", Email = "bob@example.com" }
        };

        public User? GetById(int id) =>
            _users.FirstOrDefault(u => u.Id == id);

        public User? GetByUsername(string username) =>
            _users.FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

        public IEnumerable<User> GetAll() => _users;

        public void Add(User user)
        {
            var nextId = _users.Any() ? _users.Max(u => u.Id) + 1 : 1;
            user.Id = nextId;
            _users.Add(user);
        }
    }
}
