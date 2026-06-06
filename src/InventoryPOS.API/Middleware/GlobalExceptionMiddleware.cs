using InventoryPOS.Domain.Exceptions;

namespace InventoryPOS.API.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unhalded exception occurred while processing request {Method} {Path}",
                    context.Request.Method,
                    context.Request.Path
                    );

                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var (statusCode, message) = exception switch
            {
                NotFoundException ex => (404, ex.Message),
                ValidationException ex => (400, ex.Message),
                UnauthorizedAccessException ex => (401, "Unauthorized access"),
                _ => (500, "An unexpected error occurred.")
            };

            context.Response.StatusCode = statusCode;

            await context.Response.WriteAsJsonAsync(new
            {
                error = message,
                statusCode = statusCode,
                traceId = context.TraceIdentifier,
                timestamp = DateTime.UtcNow
            });
        }
    }
}
