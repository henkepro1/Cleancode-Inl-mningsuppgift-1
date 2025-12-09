using Inlämningsuppgift_1.Controllers;
using Inlämningsuppgift_1.Domain.Entities;
using Inlämningsuppgift_1.Infrastructure.DTO.Request;
using Inlämningsuppgift_1.Infrastructure.DTO.Response;
using Inlämningsuppgift_1.Interfaces.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Inlämningsuppgift1.Tests.Controllers
{
    public class UserControllerTests
    {
        [Fact]
        public void Register_ShouldReturnBadRequest_WhenMissingFields()
        {
            var controller = new UserController(new Mock<IUserService>().Object);
            var req = new RegisterRequest { Username = "", Password = "" };

            Assert.IsType<BadRequestObjectResult>(controller.Register(req));
        }
        //
        [Fact]
        public void Register_ShouldReturnConflict_WhenUserExists()
        {
            var mock = new Mock<IUserService>();
            mock.Setup(s => s.Register("alice", "lösen", "mail")).Returns(false);

            var controller = new UserController(mock.Object);
            var req = new RegisterRequest { Username = "alice", Password = "lösen", Email = "mail" };

            Assert.IsType<ConflictObjectResult>(controller.Register(req));
        }

        [Fact]
        public void Register_ShouldReturnOk_WhenSuccessful()
        {
            var mock = new Mock<IUserService>();
            mock.Setup(s => s.Register("filip", "lösen", "mail")).Returns(true);

            var controller = new UserController(mock.Object);
            var req = new RegisterRequest { Username = "filip", Password = "lösen", Email = "mail" };

            var result = Assert.IsType<OkObjectResult>(controller.Register(req));
            var response = Assert.IsType<RegisterResponse>(result.Value);

            Assert.Equal("Registered", response.Message);
        }

        [Fact]
        public void Login_ShouldReturnUnauthorized_WhenInvalidCredentials()
        {
            var mock = new Mock<IUserService>();
            mock.Setup(s => s.Login("lisa", "fel")).Returns((string) null);

            var controller = new UserController(mock.Object);
            var req = new LoginRequest { Username = "lisa", Password = "fel" };

            Assert.IsType<UnauthorizedObjectResult>(controller.Login(req));
        }

        [Fact]
        public void Login_ShouldReturnOk_WhenValid()
        {
            var mock = new Mock<IUserService>();
            mock.Setup(s => s.Login("filip", "test123")).Returns("usertoken");

            var controller = new UserController(mock.Object);
            var req = new LoginRequest { Username = "filip", Password = "test123" };

            var result = Assert.IsType<OkObjectResult>(controller.Login(req));
            var response = Assert.IsType<LoginResponse>(result.Value);

            Assert.Equal("usertoken", response.Token);
        }

        [Fact]
        public void Profile_ShouldReturnUserData_WhenAuthorized()
        {
            var controller = new UserController(new Mock<IUserService>().Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    Items = { ["User"] = new User { Id = 1, Username = "filip", Email = "filip@mail" } }
                }
            };

            var result = Assert.IsType<OkObjectResult>(controller.Profile());
            var response = Assert.IsType<UserProfileResponse>(result.Value);

            Assert.Equal("filip", response.Username);
            Assert.Equal("filip@mail", response.Email);
            Assert.Equal(1, response.Id);
        }
    }
}
