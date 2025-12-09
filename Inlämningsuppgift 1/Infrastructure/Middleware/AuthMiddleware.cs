using Inlämningsuppgift_1.Interfaces.IServices;

namespace Inlämningsuppgift_1.Infrastructure.Middleware
{
    public class AuthMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IUserService userService)
        {
            // Only authenticate if the header exists
            if(context.Request.Headers.TryGetValue("X-Auth-Token", out var token))
            {
                var user = userService.GetUserByToken(token!);

                if(user != null)
                {
                    // Store user object in HttpContext for controller access
                    context.Items["User"] = user;
                }
            }

            await _next(context);
        }
    }
}
