using InterviewAPI.DataAccess.Data;
using InterviewAPI.Infrastructure.Extensions;
using InterviewAPI.Infrastructure.Middleware;
using Microsoft.EntityFrameworkCore;
using Serilog;

/// <summary>
/// Program.cs - Application entry point and startup configuration
/// 
/// INTERVIEW NOTES - Program.cs (Minimal Hosting Model):
/// - .NET 6+ uses minimal hosting model (no Startup.cs)
/// - Top-level statements (no Main method visible)
/// - Combines configuration, services, and middleware
/// - More concise than previous versions
/// - WebApplicationBuilder → Build() → WebApplication
/// 
/// INTERVIEW NOTES - Application Startup Flow:
/// 1. Create WebApplicationBuilder
/// 2. Configure services (Dependency Injection)
/// 3. Build application
/// 4. Configure middleware pipeline
/// 5. Run application
/// </summary>

// ========================================
// STEP 1: Create Builder
// ========================================

/// INTERVIEW NOTES - WebApplicationBuilder:
/// - Factory for creating web application
/// - Provides access to Services (DI container)
/// - Provides access to Configuration (appsettings.json)
/// - Environment information (Development, Production)
var builder = WebApplication.CreateBuilder(args);

// ========================================
// STEP 2: Configure Logging (Serilog)
// ========================================

/// INTERVIEW NOTES - Serilog Configuration:
/// - Replaces built-in logging with Serilog
/// - ReadFrom.Configuration: Reads from appsettings.json "Serilog" section
/// - Structured logging: Log objects, not just strings
/// - Multiple sinks: Console, File, Application Insights, etc.
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Host.UseSerilog(); // Use Serilog for all logging

/// INTERVIEW NOTES - Try-Catch in Program.cs:
/// - Catches startup failures
/// - Logs fatal errors
/// - Ensures application exits gracefully
try
{
    Log.Information("Starting web application");

    // ========================================
    // STEP 3: Configure Services (Dependency Injection)
    // ========================================

    /// INTERVIEW NOTES - AddControllers():
    /// - Registers MVC controllers
    /// - Adds controller activation and routing
    /// - Required for API controllers to work
    /// - Alternative: AddControllersWithViews() (MVC with Razor)
    builder.Services.AddControllers();

    /// INTERVIEW NOTES - API Documentation (Swagger/OpenAPI):
    /// - AddEndpointsApiExplorer: Discovers API endpoints
    /// - AddSwaggerGen: Generates OpenAPI specification
    /// - Swagger UI: Interactive API documentation
    /// - Useful for development and testing
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    /// INTERVIEW NOTES - Custom Service Extensions:
    /// - Extension methods organize service registration
    /// - Each method configures related services
    /// - Keeps Program.cs clean and readable
    /// - Defined in ServiceExtensions.cs

    // Database configuration
    builder.Services.AddDatabaseConfiguration(builder.Configuration);

    // Repository and Unit of Work registration
    builder.Services.AddRepositories();

    // Business services registration
    builder.Services.AddBusinessServices();

    // AutoMapper configuration
    builder.Services.AddAutoMapperConfiguration();

    // JWT authentication
    builder.Services.AddJwtAuthentication(builder.Configuration);

    // CORS policy
    builder.Services.AddCorsConfiguration();

    /// INTERVIEW NOTES - Application Insights (Optional):
    /// - Azure monitoring and analytics
    /// - Uncomment if using Application Insights
    /// - Requires InstrumentationKey in appsettings.json
    // builder.Services.AddApplicationInsightsTelemetry();

    // ========================================
    // STEP 4: Build the Application
    // ========================================

    /// INTERVIEW NOTES - Build():
    /// - Creates WebApplication from builder
    /// - All services must be registered before Build()
    /// - After Build(), configure middleware pipeline
    var app = builder.Build();

    // ========================================
    // STEP 5: Configure Middleware Pipeline
    // ========================================

    /// INTERVIEW NOTES - Middleware Pipeline:
    /// - Request flows through middleware in order
    /// - Each middleware can:
    ///   1. Process request
    ///   2. Call next middleware
    ///   3. Process response
    /// - Order matters! Authentication before Authorization, etc.
    /// 
    /// INTERVIEW NOTES - Middleware Order (Best Practice):
    /// 1. Exception handling (catch all errors)
    /// 2. HTTPS redirection
    /// 3. Static files (if any)
    /// 4. Routing
    /// 5. CORS
    /// 6. Authentication (identify user)
    /// 7. Authorization (check permissions)
    /// 8. Custom middleware
    /// 9. Endpoints (controllers)

    // Custom exception handling (MUST BE FIRST!)
    /// INTERVIEW NOTES - Exception Handling Middleware:
    /// - Wraps entire pipeline in try-catch
    /// - Catches unhandled exceptions
    /// - Returns consistent error responses
    /// - Prevents stack traces leaking to clients
    app.UseMiddleware<ExceptionHandlingMiddleware>();

    // Request logging (after exception handling)
    /// INTERVIEW NOTES - Request Logging Middleware:
    /// - Logs every request and response
    /// - Tracks request duration
    /// - Useful for debugging and monitoring
    app.UseMiddleware<RequestLoggingMiddleware>();

    // Development-only middleware
    /// INTERVIEW NOTES - Environment-Specific Middleware:
    /// - app.Environment.IsDevelopment() checks environment
    /// - Development: Detailed errors, Swagger UI
    /// - Production: Generic errors, no Swagger
    if (app.Environment.IsDevelopment())
    {
        /// INTERVIEW NOTES - Swagger (Development Only):
        /// - Interactive API documentation
        /// - Test endpoints without Postman
        /// - Auto-generated from controller attributes
        /// - Available at: /swagger
        app.UseSwagger();
        app.UseSwaggerUI();

        // Optional: Developer exception page (detailed errors)
        // app.UseDeveloperExceptionPage(); // Not needed with custom exception middleware
    }

    // HTTPS redirection
    /// INTERVIEW NOTES - HTTPS Redirection:
    /// - Redirects HTTP to HTTPS
    /// - Security: Encrypts data in transit
    /// - Required for password/token transmission
    /// - Production: Always use HTTPS
    app.UseHttpsRedirection();

    // Routing
    /// INTERVIEW NOTES - UseRouting():
    /// - Enables routing system
    /// - Matches incoming requests to endpoints
    /// - Must come before UseAuthentication and UseAuthorization
    /// - Works with [Route] attributes in controllers
    app.UseRouting();

    // CORS (must be after UseRouting, before UseAuthentication)
    /// INTERVIEW NOTES - UseCors():
    /// - Enables Cross-Origin Resource Sharing
    /// - Allows frontend apps from different domains to call API
    /// - "AllowAll" is the policy name (defined in ServiceExtensions)
    /// - Production: Use restrictive policy with specific origins
    app.UseCors("AllowAll");

    // Authentication (who you are)
    /// INTERVIEW NOTES - UseAuthentication():
    /// - Enables authentication middleware
    /// - Validates JWT tokens from Authorization header
    /// - Populates User property in controllers
    /// - Must come before UseAuthorization
    app.UseAuthentication();

    // Authorization (what you can do)
    /// INTERVIEW NOTES - UseAuthorization():
    /// - Enables authorization middleware
    /// - Checks [Authorize] attributes
    /// - Validates roles and policies
    /// - Returns 401/403 if unauthorized
    /// - Must come after UseAuthentication
    app.UseAuthorization();

    // Map controllers to endpoints
    /// INTERVIEW NOTES - MapControllers():
    /// - Maps controller actions to HTTP endpoints
    /// - Uses [Route] and [Http*] attributes
    /// - Final step in middleware pipeline
    app.MapControllers();

    // ========================================
    // STEP 6: Database Migration (Optional)
    // ========================================

    /// INTERVIEW NOTES - Automatic Database Migration:
    /// - Applies pending migrations on startup
    /// - Creates database if it doesn't exist
    /// - Useful for development
    /// - Production: Use manual migrations or CI/CD pipeline
    /// - Comment out if using Database First (no migrations)
    /*
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        dbContext.Database.Migrate(); // Apply pending migrations
    }
    */

    // ========================================
    // STEP 7: Run the Application
    // ========================================

    /// INTERVIEW NOTES - Run():
    /// - Starts the web server (Kestrel)
    /// - Listens for HTTP requests
    /// - Blocks until application shutdown
    /// - Ctrl+C or closing terminal stops the server
    app.Run();
}
catch (Exception ex)
{
    /// INTERVIEW NOTES - Startup Error Handling:
    /// - Catches configuration errors
    /// - Catches dependency injection errors
    /// - Logs fatal errors
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    /// INTERVIEW NOTES - Cleanup:
    /// - Flushes log buffers
    /// - Closes log files
    /// - Ensures all logs are written
    Log.CloseAndFlush();
}

/// INTERVIEW NOTES - Key Differences: .NET Core vs .NET Framework:
/// - .NET Core: Cross-platform (Windows, Linux, macOS)
/// - Built-in DI container (no need for Autofac)
/// - Kestrel web server (faster than IIS)
/// - appsettings.json (instead of web.config)
/// - Middleware pipeline (instead of HTTP modules)
/// - No System.Web dependency (cleaner, faster)
