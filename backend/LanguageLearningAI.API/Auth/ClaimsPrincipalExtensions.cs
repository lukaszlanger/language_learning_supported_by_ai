using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace LanguageLearningAI.API.Auth
{
    public static class ClaimsPrincipalExtensions
    {
        public static string GetUserId(this ClaimsPrincipal principal) =>
            principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? throw new UnauthorizedAccessException("Authenticated user has no subject claim.");
    }
}
