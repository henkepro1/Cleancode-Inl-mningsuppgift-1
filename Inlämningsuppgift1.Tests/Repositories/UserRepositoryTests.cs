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
    public class UserRepositoryTests
    {
        [Fact]
        public void GetById_ShouldReturnUser_WhenExists()
        {
            IUserRepository repo = new FakeUserRepository();

            var user = repo.GetById(1);

            Assert.NotNull(user);
            Assert.Equal(1, user.Id);
        }

        [Fact]
        public void GetById_ShouldReturnNull_WhenNotFound()
        {
            IUserRepository repo = new FakeUserRepository();

            var user = repo.GetById(999);

            Assert.Null(user);
        }

        [Fact]
        public void GetByUsername_ShouldReturnCorrectUser_CaseInsensitive()
        {
            IUserRepository repo = new FakeUserRepository();

            var user = repo.GetByUsername("ALICE");

            Assert.NotNull(user);
            Assert.Equal("alice", user!.Username, ignoreCase: true);
        }

        [Fact]
        public void Add_ShouldCreateUniqueId()
        {
            IUserRepository repo = new FakeUserRepository();

            repo.Add(new User { Username = "charlie", Password = "x", Email = "c@c.c" });

            var added = repo.GetByUsername("charlie");

            Assert.NotNull(added);
            Assert.True(added!.Id > 2);
        }

        [Fact]
        public void GetAll_ShouldReturnInitialUsers()
        {
            IUserRepository repo = new FakeUserRepository();

            var all = repo.GetAll();

            Assert.True(all.Count() >= 2);
        }
    }
}

public class FakeUserRepository : IUserRepository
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
