using Microsoft.AspNetCore.Identity;

namespace EventBox.Identity.API.Entities
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTimeUtc { get; set; }
    }
}
