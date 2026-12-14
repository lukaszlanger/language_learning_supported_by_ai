using System.Security.Claims;
using System.Text;
using LanguageLearningAI.Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace LanguageLearningAI.API.Auth
{
    public class JwtTokenService
    {
        private readonly JwtOptions _options;

        public JwtTokenService(IOptions<JwtOptions> options)
        {
            _options = options.Value;
        }

        public string CreateToken(User user)
        {
            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                    new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                }),
                Issuer = _options.Issuer,
                Audience = _options.Audience,
                Expires = DateTime.UtcNow.AddMinutes(_options.ExpiryMinutes),
                SigningCredentials = new SigningCredentials(GetSigningKey(_options), SecurityAlgorithms.HmacSha256)
            };

            return new JsonWebTokenHandler().CreateToken(descriptor);
        }

        public static SymmetricSecurityKey GetSigningKey(JwtOptions options)
        {
            var keyBytes = Encoding.UTF8.GetBytes(options.Key ?? string.Empty);
            if (keyBytes.Length < 32)
            {
                throw new InvalidOperationException(
                    "Jwt:Key is missing or shorter than 32 bytes. Set it with 'dotnet user-secrets set Jwt:Key <value>' or the Jwt__Key environment variable.");
            }

            return new SymmetricSecurityKey(keyBytes);
        }
    }
}
