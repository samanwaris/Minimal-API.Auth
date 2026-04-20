using System.Text.Json;

namespace Minimal_API.Auth.Common
{
    public class ResponseWrapper
    {
        private readonly RequestDelegate _next;
        public ResponseWrapper(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var originalBody = context.Response.Body;

            using var memoryStream = new MemoryStream();
            context.Response.Body = memoryStream;

            try
            {
                await _next(context);

                if (context.Response.HasStarted)
                    return;

                memoryStream.Seek(0, SeekOrigin.Begin);

                var bodyText = await new StreamReader(memoryStream).ReadToEndAsync();

                context.Response.Body = originalBody;

                //Skip jika kosong / bukan JSON
                if (ShouldSkip(context, bodyText))
                {
                    await context.Response.WriteAsync(bodyText);
                    return;
                }

                //Hindari double wrap
                if (IsAlreadyWrapped(bodyText))
                {
                    await context.Response.WriteAsync(bodyText);
                    return;
                }

                object? data;

                try
                {
                    data = JsonSerializer.Deserialize<object>(bodyText);
                }
                catch
                {
                    data = bodyText;
                }

                var isSuccess = context.Response.StatusCode < 400;

                object response;

                if (isSuccess)
                {
                    response = ApiResponse<object>.SuccessResponse(
                        data!,
                        GetDefaultMessage(context.Response.StatusCode)
                    );
                }
                else
                {
                    response = ApiResponse<object>.FailResponse(
                        GetDefaultMessage(context.Response.StatusCode),
                        data
                    );
                }

                context.Response.ContentType = "application/json";

                var json = JsonSerializer.Serialize(response);

                await context.Response.WriteAsync(json);
            }
            catch
            {
                context.Response.Body = originalBody;
                throw;
            }
        }

        private bool ShouldSkip(HttpContext context, string bodyText)
        {
            if (string.IsNullOrWhiteSpace(bodyText))
                return true;

            if (context.Response.ContentType == null)
                return true;

            if (!context.Response.ContentType.Contains("application/json"))
                return true;

            return false;
        }

        private bool IsAlreadyWrapped(string bodyText)
        {
            return bodyText.Contains("\"success\"") &&
                   bodyText.Contains("\"message\"");
        }

        private string GetDefaultMessage(int statusCode)
        {
            return statusCode switch
            {
                200 => "Success",
                201 => "Created",
                400 => "Bad Request",
                401 => "Unauthorized",
                403 => "Forbidden",
                404 => "Not Found",
                500 => "Internal Server Error",
                _ => "Response"
            };
        }
    }
}
