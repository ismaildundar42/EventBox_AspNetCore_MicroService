using EventBox.Identity.API.Entities;
using System.Security.Claims;

namespace EventBox.Identity.API.Services
{
    public interface ITokenService
    {
        (string Token, DateTime ExpiresAtUtc) GenerateAccessToken(AppUser user, IList<string> roles);
        string GenerateRefreshToken();
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}
