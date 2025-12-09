using Inlämningsuppgift_1.Domain.Entities;
using Inlämningsuppgift_1.Infrastructure;
using Inlämningsuppgift_1.Infrastructure.DTO.Request;
using Inlämningsuppgift_1.Infrastructure.DTO.Response;
using Inlämningsuppgift_1.Interfaces.IServices;
using Inlämningsuppgift_1.Services;
using Microsoft.AspNetCore.Mvc;

namespace Inlämningsuppgift_1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest req)
        {
            if(string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest("Username and password required.");

            var created = _userService.Register(req.Username, req.Password, req.Email);
            if(!created) return Conflict("User already exists.");

            return Ok(new RegisterResponse { Message = "Registered" });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest req)
        {
            if(string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest("Missing credentials.");

            var token = _userService.Login(req.Username, req.Password);
            if(token == null) return Unauthorized("Invalid credentials.");

            return Ok(new LoginResponse { Token = token });
        }

        [AuthorizeUser]
        [HttpGet("profile")]
        public IActionResult Profile()
        {
            var user = HttpContext.Items["User"] as User;

            return Ok(new UserProfileResponse
            {
                Username = user.Username,
                Email = user.Email,
                Id = user.Id
            });
        }
    }
}
