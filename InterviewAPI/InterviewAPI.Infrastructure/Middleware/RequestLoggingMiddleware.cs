using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Threading.Tasks;

namespace InterviewAPI.Infrastructure.Middleware
{
    /// <summary>
    /// Request/Response Logging Middleware
    /// 
    /// INTERVIEW NOTES - Purpose:
    /// - Logs every HTTP request and response
    /// - Tracks request duration (performance monitoring)
    /// - Useful for debugging, auditing, and monitoring
    /// - Can be extended to log request/response bodies
    /// 
    /// INTERVIEW NOTES - Production Considerations:
    /// - Be careful logging sensitive data (passwords, tokens)
    /// - Can impact performance if logging too much
    /// - Consider async logging to avoid blocking
    /// - Use appropriate log levels
    /// - May want to exclude health check endpoints
    /// </summary>
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        /// <summary>
        /// Logs request and response with duration
        /// 
        /// INTERVIEW NOTES - Stopwatch for Performance:
        /// - Measures elapsed time accurately
        /// - High-resolution timer
        /// - Better than DateTime subtraction
        /// - Useful for identifying slow requests
        /// </summary>
        public async Task InvokeAsync(HttpContext context)
        {
            // Start timing
            var stopwatch = Stopwatch.StartNew();

            // Log incoming request
            // INTERVIEW NOTES - Request Information:
            // - HTTP Method (GET, POST, etc.)
            // - Path (URL path)
            // - QueryString (URL parameters)
            // - User identity (if authenticated)
            _logger.LogInformation(
                "Incoming {Method} request to {Path}{QueryString}",
                context.Request.Method,
                context.Request.Path,
                context.Request.QueryString);

            try
            {
                // Call next middleware
                await _next(context);
            }
            finally
            {
                // Stop timing
                stopwatch.Stop();

                // Log response
                // INTERVIEW NOTES - Response Information:
                // - Status code (200, 404, 500, etc.)
                // - Duration in milliseconds
                // - Finally block ensures this always runs
                _logger.LogInformation(
                    "Completed {Method} {Path}{QueryString} with status code {StatusCode} in {Duration}ms",
                    context.Request.Method,
                    context.Request.Path,
                    context.Request.QueryString,
                    context.Response.StatusCode,
                    stopwatch.ElapsedMilliseconds);

                // INTERVIEW NOTES - Performance Monitoring:
                // - Log warning if request is slow (example)
                if (stopwatch.ElapsedMilliseconds > 1000) // 1 second threshold
                {
                    _logger.LogWarning(
                        "Slow request detected: {Method} {Path} took {Duration}ms",
                        context.Request.Method,
                        context.Request.Path,
                        stopwatch.ElapsedMilliseconds);
                }
            }
        }

        // Additional features that could be added:
        
        // Log request body (be careful with sensitive data!)
        // private async Task<string> GetRequestBodyAsync(HttpContext context)
        // {
        //     context.Request.EnableBuffering(); // Allow reading body multiple times
        //     using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
        //     var body = await reader.ReadToEndAsync();
        //     context.Request.Body.Position = 0; // Reset for next middleware
        //     return body;
        // }

        // Log response body
        // Requires wrapping response stream
    }
}
