using Minimal_API.Auth.Models;
using Minimal_API.Auth.Services;

namespace Minimal_API.Auth.Endpoints
{
    public static class AuthEndpoints
    {
        public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapPost("/login", async (LoginRequest req, IAuthService service) =>
            {
                var result = await service.LoginAsync(req);
                return Results.Ok(result);
            });

            app.MapPost("/refresh-token", async (RefreshTokenRequest req, IAuthService service) =>
            {
                var result = await service.RefreshTokenAsync(req.RefreshToken);
                return Results.Ok(result);
            });
        }
    }
}
