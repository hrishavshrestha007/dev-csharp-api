using BetApi.Models.Dtos.Auth;
using BetApi.Services.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BetApi.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterReqDto request)
        {
            var wasRegistered = await _authService.RegisterUserAsync(
                request.Username,
                request.Password
            );

            if (!wasRegistered)
            {
                return Problem(
                    title: "Registration failed",
                    detail: "The username is already taken.",
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            return NoContent();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginReqDto request)
        {
            var isValidUser = await _authService.ValidateUserAsync(
                request.Username,
                request.Password
            );

            if (!isValidUser)
            {
                return Problem(
                    title: "Authentication failed",
                    detail: "The username or password is incorrect.",
                    statusCode: StatusCodes.Status401Unauthorized
                );
            }

            var user = await _authService.GetUserByUsernameAsync(request.Username);

            if (user == null)
            {
                return Problem(
                    title: "Authentication failed",
                    detail: "The username or password is incorrect.",
                    statusCode: StatusCodes.Status401Unauthorized
                );
            }
            var token = _authService.GenerateToken(user);

            return Ok(new
            {
                Token = token
            });
        }
    }
}
