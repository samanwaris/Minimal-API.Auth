using Minimal_API.Auth.Models;
using Minimal_API.Auth.Security;

namespace Minimal_API.Auth.Repositories
{
    public class UserRepository : IUserRepository
    {
        private static List<User> _users = new()
        {
            new User
            {
                userId = "9bcx76y15",
                Username = "admin",
                PasswordHash = new PasswordHasher().Hash("password")
            }
        };

        public Task<User?> GetByUsernameAsync(string username)
        {
            return Task.FromResult(_users.FirstOrDefault(x => x.Username == username));
        }

        public Task<User?> GetByRefreshTokenAsync(string token)
        {
            return Task.FromResult(_users.FirstOrDefault(x => x.RefreshToken == token));
        }

        public Task UpdateAsync(string userId)
        {
            return Task.CompletedTask;
        }
    }
}
