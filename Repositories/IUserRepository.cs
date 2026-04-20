using Minimal_API.Auth.Models;

namespace Minimal_API.Auth.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByRefreshTokenAsync(string token);
        Task UpdateAsync(string userId);
    }
}
