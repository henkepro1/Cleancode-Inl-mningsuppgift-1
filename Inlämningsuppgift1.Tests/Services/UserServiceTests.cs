using Inlämningsuppgift_1.Domain.Entities;
using Inlämningsuppgift_1.Interfaces.IRepository;
using Inlämningsuppgift_1.Services;
using Moq;

namespace Inlämningsuppgift1.Tests.Services
{
    public class UserServiceTests
    {
        [Fact]
        public void Register_ShouldReturnFalse_WhenUserAlreadyExists()
        {
            var userRepo = new Mock<IUserRepository>();
            var tokenRepo = new Mock<ITokenRepository>();

            userRepo.Setup(r => r.GetByUsername("alice")).Returns(new User { Username = "alice" });

            var userService = new UserService(userRepo.Object, tokenRepo.Object);

            var result = userService.Register("alice", "lösenord123", "email");

            Assert.False(result);
        }

        [Fact]
        public void Register_ShouldReturnTrue_WhenUserIsNew()
        {
            var userRepo = new Mock<IUserRepository>();
            var tokenRepo = new Mock<ITokenRepository>();

            var userService = new UserService(userRepo.Object, tokenRepo.Object);

            var result = userService.Register("bob", "lösen", "mail");

            Assert.True(result);
            userRepo.Verify(r => r.Add(It.IsAny<User>()), Times.Once);
        }

        [Fact]
        public void Login_ShouldReturnNull_WhenInvalidCredentials()
        {
            var userRepo = new Mock<IUserRepository>();
            var tokenRepo = new Mock<ITokenRepository>();

            userRepo.Setup(r => r.GetByUsername("bob"))
                    .Returns(new User { Username = "bob", Password = "lösen" });

            var userService = new UserService(userRepo.Object, tokenRepo.Object);

            var token = userService.Login("bob", "wrong");

            Assert.Null(token);
        }

        [Fact]
        public void Login_ShouldGenerateToken_WhenCredentialsValid()
        {
            var userRepo = new Mock<IUserRepository>();
            var tokenRepo = new Mock<ITokenRepository>();

            userRepo.Setup(r => r.GetByUsername("bob"))
                    .Returns(new User { Id = 1, Username = "bob", Password = "lösen" });

            var userService = new UserService(userRepo.Object, tokenRepo.Object);

            var token = userService.Login("bob", "lösen");

            Assert.NotNull(token);
            tokenRepo.Verify(r => r.StoreToken(It.IsAny<string>(), 1), Times.Once);
        }

        [Fact]
        public void GetUserByToken_ShouldReturnUser_WhenTokenExists()
        {
            var userRepo = new Mock<IUserRepository>();
            var tokenRepo = new Mock<ITokenRepository>();

            tokenRepo.Setup(t => t.GetUserIdFromToken("tkn")).Returns(2);
            userRepo.Setup(r => r.GetById(2)).Returns(new User { Id = 2 });

            var userService = new UserService(userRepo.Object, tokenRepo.Object);

            var user = userService.GetUserByToken("tkn");

            Assert.NotNull(user);
            Assert.Equal(2, user.Id);
        }

        [Fact]
        public void GetUserByToken_ShouldReturnNull_WhenTokenInvalid()
        {
            var userRepo = new Mock<IUserRepository>();
            var tokenRepo = new Mock<ITokenRepository>();

            tokenRepo.Setup(t => t.GetUserIdFromToken("bad")).Returns((int?) null);

            var userService = new UserService(userRepo.Object, tokenRepo.Object);

            var user = userService.GetUserByToken("bad");

            Assert.Null(user);
        }
    }
}
