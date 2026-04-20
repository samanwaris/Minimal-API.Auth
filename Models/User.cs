namespace Minimal_API.Auth.Models
{
    public class User
    {
        public string userId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }

        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiry { get; set; }
    }
}
