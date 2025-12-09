using Inlämningsuppgift_1.Domain.Entities;
using Inlämningsuppgift_1.Interfaces.IRepository;
using Inlämningsuppgift_1.Interfaces.IServices;

namespace Inlämningsuppgift_1.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;
        private readonly ITokenRepository _tokenRepo;

        public UserService(IUserRepository userRepo, ITokenRepository tokenRepo)
        {
            _userRepo = userRepo;
            _tokenRepo = tokenRepo;
        }

        public bool Register(string username, string password, string email)
        {
            var existing = _userRepo.GetByUsername(username);
            if(existing != null) return false;

            var user = new User
            {
                Username = username,
                Password = password,
                Email = email
            };

            _userRepo.Add(user);
            return true;
        }

        public string? Login(string username, string password)
        {
            var user = _userRepo.GetByUsername(username);
            if(user == null || user.Password != password) return null;

            var token = "token-" + Guid.NewGuid().ToString();
            _tokenRepo.StoreToken(token, user.Id);
            return token;
        }

        public User? GetUserByToken(string token)
        {
            var id = _tokenRepo.GetUserIdFromToken(token);
            if(id == null) return null;

            return _userRepo.GetById(id.Value);
        }
    }
}
