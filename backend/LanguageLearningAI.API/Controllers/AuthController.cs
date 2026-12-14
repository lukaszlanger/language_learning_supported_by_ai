using LanguageLearningAI.API.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using LanguageLearningAI.Core.Dtos;
using LanguageLearningAI.Service.Services;

namespace LanguageLearningAI.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly JwtTokenService _tokenService;

        public AuthController(AuthService authService, JwtTokenService tokenService)
        {
            _authService = authService;
            _tokenService = tokenService;
        }

        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync([FromBody] RegisterDto registerDto)
        {
            var result = await _authService.RegisterUserAsync(registerDto);
            if (result.Succeeded)
            {
                return Ok("User registered successfully.");
            }

            return BadRequest(result.Errors);
        }

        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync([FromBody] LoginDto loginDto)
        {
            var (result, user) = await _authService.LoginUserAsync(loginDto);
            if (!result.Succeeded || user == null)
            {
                return Unauthorized(new { message = "Invalid login attempt." });
            }

            var userDto = await _authService.GetUserByIdAsync(user.Id);
            return Ok(new { token = _tokenService.CreateToken(user), user = userDto });
        }

        [HttpGet("me")]
        public async Task<ActionResult<UserDto>> GetCurrentUserAsync()
        {
            var user = await _authService.GetUserByIdAsync(User.GetUserId());
            return user == null ? NotFound() : Ok(user);
        }
    }
}