using Minimal_API.Auth.Models;
using Minimal_API.Auth.Repositories;
using Minimal_API.Auth.Security;
using static Minimal_API.Auth.Common.ExceptionHandler;

namespace Minimal_API.Auth.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly JWTHelper _jwtHelper;
        private readonly PasswordHasher _passwordHasher;

        public AuthService(IUserRepository userRepository, JWTHelper jwtHelper, PasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _jwtHelper = jwtHelper;
            _passwordHasher = passwordHasher;
        }

        public async Task<TokenResponse> LoginAsync(LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.Username))
                throw new BadRequestExceptions("Username is required");

            if (string.IsNullOrEmpty(request.Password))
                throw new BadRequestExceptions("Password is required");

            var user = await _userRepository.GetByUsernameAsync(request.Username);

            if (user == null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
                throw new UnauthorizedException("Invalid credentials");

            var accessToken = _jwtHelper.GenerateAccessToken(user.Username);
            var refreshToken = _jwtHelper.GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);

            await _userRepository.UpdateAsync(user.userId);

            return new TokenResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }

        public async Task<TokenResponse> RefreshTokenAsync(string refreshToken)
        {
            if (string.IsNullOrEmpty(refreshToken))
                throw new BadRequestExceptions("refreshToken is required");


            var user = await _userRepository.GetByRefreshTokenAsync(refreshToken);
            if (user == null || user.RefreshTokenExpiry < DateTime.UtcNow)
                throw new UnauthorizedException("Invalid refresh token");

            // TOKEN ROTATION
            var newRefreshToken = _jwtHelper.GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);

            await _userRepository.UpdateAsync(user.userId);

            return new TokenResponse
            {
                AccessToken = _jwtHelper.GenerateAccessToken(user.Username),
                RefreshToken = newRefreshToken
            };
        }

    }
}
