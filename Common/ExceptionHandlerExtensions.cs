using Microsoft.AspNetCore.Diagnostics;
using static Minimal_API.Auth.Common.ExceptionHandler;

namespace Minimal_API.Auth.Common
{
    public static class ExceptionHandlerExtensions
    {
        public static void UseCustomExceptionHandler(this IApplicationBuilder app)
        {
            app.UseExceptionHandler(appError =>
            {
                appError.Run(async context =>
                {
                    var exception = context.Features
                        .Get<IExceptionHandlerFeature>()?.Error;

                    context.Response.ContentType = "application/json";

                    switch (exception)
                    {
                        case BadRequestExceptions ex:
                            context.Response.StatusCode = StatusCodes.Status400BadRequest;
                            await context.Response.WriteAsJsonAsync(
                                ApiResponse<object>.FailResponse(ex.Message, ex.Errors)
                            );
                            break;

                        case UnauthorizedException ex:
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            await context.Response.WriteAsJsonAsync(
                                ApiResponse<object>.FailResponse(ex.Message)
                            );
                            break;

                        default:
                            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                            await context.Response.WriteAsJsonAsync(
                                ApiResponse<object>.FailResponse("Internal Server Error")
                            );
                            break;
                    }
                });
            });
        }
    }
}
