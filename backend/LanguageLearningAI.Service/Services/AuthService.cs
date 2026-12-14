using LanguageLearningAI.Core.Dtos;
using LanguageLearningAI.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace LanguageLearningAI.Service.Services
{
    public class AuthService
    {
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;

        public AuthService(
            SignInManager<User> signInManager,
            UserManager<User> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public async Task<IdentityResult> RegisterUserAsync(RegisterDto registerDto)
        {
            var existingUser = await _userManager.FindByEmailAsync(registerDto.Email);
            if (existingUser != null)
            {
                return IdentityResult.Failed(new IdentityError { Description = "User already exists." });
            }

            var user = new User
            {
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                Email = registerDto.Email,
                UserName = registerDto.Email,
                NativeLanguage = registerDto.NativeLanguage
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);
            return result;
        }

        /// <summary>
        /// Verifies credentials without issuing a cookie. Failed attempts count toward Identity lockout.
        /// </summary>
        public async Task<(SignInResult Result, User? User)> LoginUserAsync(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null) return (SignInResult.Failed, null);
            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, lockoutOnFailure: true);
            return (result, result.Succeeded ? user : null);
        }

        public async Task<UserDto?> GetUserByIdAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return null;
            return new UserDto
            {
                Id = user.Id,
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                NativeLanguage = user.NativeLanguage
            };
        }
    }
}