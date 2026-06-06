using System.Diagnostics;

namespace InventoryPOS.API.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        private static readonly string[] _skipPaths = { "/health", "/swagger", "/favicon.ico" };

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value ?? "";

            if (_skipPaths.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase)))
            {
                await _next(context);
                return;
            }

            var stopwatch = Stopwatch.StartNew();
            var method = context.Request.Method;
            var clientIp = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

            _logger.LogInformation(
                "Incoming request: {Method} {Path} from {ClientIp}",
                method, path, clientIp);

            await _next(context);

            stopwatch.Stop();
            var statusCode = context.Response.StatusCode;
            var elapsed = stopwatch.ElapsedMilliseconds;

            _logger.LogInformation(
                "Completed request: {Method} {Path} from {ClientIp} with status {StatusCode} in {Elapsed} ms",
                method, path, clientIp, statusCode, elapsed);
        }
    }
}