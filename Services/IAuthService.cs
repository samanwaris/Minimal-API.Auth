using Minimal_API.Auth.Models;

namespace Minimal_API.Auth.Services
{
    public interface IAuthService
    {
        Task<TokenResponse> LoginAsync(LoginRequest request);
        Task<TokenResponse> RefreshTokenAsync(string request);
    }
}
