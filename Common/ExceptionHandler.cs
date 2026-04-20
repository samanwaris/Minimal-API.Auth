namespace Minimal_API.Auth.Common
{
    public class ExceptionHandler
    {
        public class UnauthorizedException : Exception
        {
            public UnauthorizedException(string message) : base(message) { }
        }

        public class BadRequestExceptions : Exception
        {
            public object? Errors { get; }

            public BadRequestExceptions(string message) : base(message) { }

            public BadRequestExceptions(string message, object? errors) : base(message)
            {
                Errors = errors;
            }
        }
    }
}
