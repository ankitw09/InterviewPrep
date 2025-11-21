using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace InterviewAPI.Infrastructure.Middleware
{
    /// <summary>
    /// Global Exception Handling Middleware
    /// 
    /// INTERVIEW NOTES - Middleware in ASP.NET Core:
    /// - Components that form the request pipeline
    /// - Execute in order: Request → M1 → M2 → M3 → Endpoint → M3 → M2 → M1 → Response
    /// - Each middleware can:
    ///   1. Pass request to next middleware
    ///   2. Short-circuit (return response immediately)
    ///   3. Modify request before next middleware
    ///   4. Modify response after next middleware
    /// 
    /// INTERVIEW NOTES - Exception Handling Middleware:
    /// - Wraps entire pipeline in try-catch
    /// - Catches unhandled exceptions from any layer
    /// - Provides consistent error responses
    /// - Logs errors for debugging
    /// - Prevents stack traces leaking to clients (security)
    /// 
    /// INTERVIEW NOTES - Middleware Order Matters:
    /// - This should be FIRST in pipeline (to catch all exceptions)
    /// - Typical order:
    ///   1. Exception handling
    ///   2. HTTPS redirection
    ///   3. Static files
    ///   4. Routing
    ///   5. CORS
    ///   6. Authentication
    ///   7. Authorization
    ///   8. Custom middleware
    ///   9. Endpoints
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        /// <summary>
        /// Next middleware in the pipeline
        /// 
        /// INTERVIEW NOTES - RequestDelegate:
        /// - Represents the next middleware component
        /// - Called with await _next(context)
        /// - If not called, pipeline short-circuits
        /// </summary>
        private readonly RequestDelegate _next;
        
        /// <summary>
        /// Logger for error logging
        /// 
        /// INTERVIEW NOTES - ILogger in Middleware:
        /// - Can't use constructor injection for ILogger<T> (middleware is singleton)
        /// - Use ILoggerFactory to create logger instead
        /// - Or use ILogger<ExceptionHandlingMiddleware> if middleware is registered per-request
        /// </summary>
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        /// <summary>
        /// Constructor
        /// 
        /// INTERVIEW NOTES - Middleware Constructor:
        /// - RequestDelegate always first parameter
        /// - Other dependencies can be injected
        /// - Middleware is instantiated once (singleton lifetime)
        /// - Don't inject scoped services in constructor (use InvokeAsync parameter instead)
        /// </summary>
        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next ?? throw new ArgumentNullException(nameof(next));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Middleware execution method
        /// 
        /// INTERVIEW NOTES - InvokeAsync Method:
        /// - Required method name (or "Invoke")
        /// - Must be public
        /// - Must return Task
        /// - First parameter must be HttpContext
        /// - Additional parameters are scoped services (resolved per request)
        /// - Example: InvokeAsync(HttpContext context, IUserService userService)
        /// </summary>
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Call next middleware in pipeline
                // INTERVIEW NOTES - await _next(context):
                // - Passes control to next middleware
                // - Waits for response to come back
                // - If exception occurs downstream, caught by this try-catch
                await _next(context);
            }
            catch (Exception ex)
            {
                // Handle exception
                // INTERVIEW NOTES - Exception Handling:
                // - Log full exception details (stack trace, inner exceptions)
                // - Return user-friendly error message (no technical details)
                // - Set appropriate HTTP status code
                // - Return consistent JSON format
                _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
                
                await HandleExceptionAsync(context, ex);
            }
        }

        /// <summary>
        /// Handles the exception and returns error response
        /// 
        /// INTERVIEW NOTES - Error Response Strategy:
        /// - Different status codes for different exception types
        /// - Production: Hide technical details (security)
        /// - Development: Can include stack trace
        /// - Consistent JSON format for all errors
        /// - Helps client apps handle errors uniformly
        /// </summary>
        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // Prepare response
            context.Response.ContentType = "application/json";
            
            // Determine status code and error message based on exception type
            // INTERVIEW NOTES - HTTP Status Codes:
            // - 400 Bad Request: Client error (validation, business rule)
            // - 401 Unauthorized: Authentication required
            // - 403 Forbidden: Authenticated but not authorized
            // - 404 Not Found: Resource doesn't exist
            // - 409 Conflict: State conflict (e.g., duplicate email)
            // - 500 Internal Server Error: Unexpected server error
            var statusCode = exception switch
            {
                InvalidOperationException => HttpStatusCode.BadRequest, // Business rule violation
                UnauthorizedAccessException => HttpStatusCode.Unauthorized, // Auth failed
                ArgumentException => HttpStatusCode.BadRequest, // Invalid argument
                KeyNotFoundException => HttpStatusCode.NotFound, // Resource not found
                _ => HttpStatusCode.InternalServerError // Unknown error
            };

            // Create error response object
            // INTERVIEW NOTES - Error Response Format:
            // - Consistent structure for all errors
            // - StatusCode: HTTP status code number
            // - Message: User-friendly error message
            // - Details: Optional technical details (development only)
            var errorResponse = new
            {
                StatusCode = (int)statusCode,
                Message = GetUserFriendlyMessage(exception, statusCode),
                // Details = exception.StackTrace // Include in development only
            };

            // Set status code
            context.Response.StatusCode = (int)statusCode;

            // Serialize and write response
            // INTERVIEW NOTES - JSON Serialization:
            // - System.Text.Json (built-in, modern, fast)
            // - Alternative: Newtonsoft.Json (more features)
            // - CamelCase naming for JavaScript compatibility
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var json = JsonSerializer.Serialize(errorResponse, options);
            await context.Response.WriteAsync(json);
        }

        /// <summary>
        /// Gets user-friendly error message
        /// 
        /// INTERVIEW NOTES - User-Friendly Messages:
        /// - Don't expose internal details (security)
        /// - Provide actionable information
        /// - Consistent tone and format
        /// - Log technical details, return friendly message
        /// </summary>
        private static string GetUserFriendlyMessage(Exception exception, HttpStatusCode statusCode)
        {
            return statusCode switch
            {
                HttpStatusCode.BadRequest => exception.Message, // Business exceptions have user-friendly messages
                HttpStatusCode.Unauthorized => "Authentication required. Please login.",
                HttpStatusCode.Forbidden => "You don't have permission to access this resource.",
                HttpStatusCode.NotFound => "The requested resource was not found.",
                _ => "An unexpected error occurred. Please try again later." // Generic for 500 errors
            };
        }
    }
}
