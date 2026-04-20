using System.ComponentModel.DataAnnotations;

namespace Minimal_API.Auth.Models
{
    public class RefreshTokenRequest
    {
        [Required(ErrorMessage = "Refresh token is required")]
        public string RefreshToken { get; set; }
    }
}
