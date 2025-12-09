using Inlämningsuppgift_1.Domain.Entities;
using Inlämningsuppgift_1.Infrastructure.Middleware;
using Inlämningsuppgift_1.Interfaces.IServices;
using Microsoft.AspNetCore.Http;
using Moq;

namespace Inlämningsuppgift1.Tests.Middleware
{

    public class AuthMiddlewareTests
    {
        [Fact]
        public async Task Middleware_ShouldAttachUser_WhenTokenIsValid()
        {
            var context = new DefaultHttpContext();
            context.Request.Headers["X-Auth-Token"] = "asdf";

            var mockUserService = new Mock<IUserService>();
            mockUserService.Setup(s => s.GetUserByToken("asdf")).Returns(new User { Id = 10, Username = "tester" });

            var middleware = new AuthMiddleware(context => Task.CompletedTask);

            await middleware.InvokeAsync(context, mockUserService.Object);

            Assert.NotNull(context.Items["User"]);
        }

        [Fact]
        public async Task Middleware_ShouldNotAttachUser_WhenTokenIsMissing()
        {
            var context = new DefaultHttpContext();
            var mockUserService = new Mock<IUserService>();

            var middleware = new AuthMiddleware(_ => Task.CompletedTask);

            await middleware.InvokeAsync(context, mockUserService.Object);

            Assert.False(context.Items.ContainsKey("User"));
        }
    }
}
