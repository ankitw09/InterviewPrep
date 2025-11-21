using InterviewAPI.Business.Interfaces;
using InterviewAPI.Business.Mapping;
using InterviewAPI.Business.Services;
using InterviewAPI.Core.Interfaces;
using InterviewAPI.DataAccess.Data;
using InterviewAPI.DataAccess.Repositories;
using InterviewAPI.DataAccess.UnitOfWork;
using InterviewAPI.Infrastructure.Security;
using InterviewAPI.Infrastructure.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace InterviewAPI.Infrastructure.Extensions
{
    /// <summary>
    /// Service Extensions - Extension methods for configuring services in Dependency Injection container
    /// 
    /// INTERVIEW NOTES - Extension Methods:
    /// - Static methods that "extend" existing types
    /// - Syntax: this IServiceCollection services (first parameter with 'this')
    /// - Allows method chaining: services.AddDbContext().AddRepositories().AddBusinessServices()
    /// - Organizes configuration into logical groups
    /// - Keeps Program.cs clean and readable
    /// 
    /// INTERVIEW NOTES - Why Extension Methods?:
    /// - Separation of Concerns: Each method configures related services
    /// - Reusability: Can use in multiple projects
    /// - Testability: Easy to test configuration
    /// - Readability: Clear, semantic configuration
    /// - Maintainability: Changes to one area don't affect others
    /// 
    /// INTERVIEW NOTES - IServiceCollection:
    /// - ASP.NET Core's built-in DI container
    /// - Registers services with lifetime (Singleton, Scoped, Transient)
    /// - Services resolved automatically in constructors
    /// </summary>
    public static class ServiceExtensions
    {
        /// <summary>
        /// Configures database context and connection
        /// 
        /// INTERVIEW NOTES - AddDbContext:
        /// - Registers ApplicationDbContext in DI container
        /// - Scoped lifetime: New instance per HTTP request
        /// - Disposed automatically at end of request
        /// - Connection string from appsettings.json
        /// 
        /// INTERVIEW NOTES - Service Lifetimes:
        /// - Transient: New instance every time (stateless, lightweight)
        /// - Scoped: New instance per request (DbContext, UnitOfWork)
        /// - Singleton: Single instance for app lifetime (Configuration, Logging)
        /// 
        /// INTERVIEW NOTES - Why Scoped for DbContext?:
        /// - One DbContext per request ensures consistency
        /// - All repositories share same context = same transaction
        /// - Disposed after request = connection released
        /// - Prevents concurrency issues (DbContext not thread-safe)
        /// </summary>
        public static IServiceCollection AddDatabaseConfiguration(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Get connection string from appsettings.json
            // INTERVIEW NOTES - Configuration:
            // - IConfiguration reads appsettings.json
            // - GetConnectionString() reads "ConnectionStrings" section
            // - Different connection strings for different environments (Dev, Staging, Prod)
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            // Register DbContext
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                // Configure SQL Server provider
                // INTERVIEW NOTES - UseSqlServer:
                // - Configures EF Core to use SQL Server
                // - Other providers: UseNpgsql (PostgreSQL), UseMySql (MySQL), UseInMemoryDatabase (Testing)
                // - Connection string contains: Server, Database, credentials, options
                options.UseSqlServer(connectionString);

                // Optional: Enable sensitive data logging (Development only!)
                // options.EnableSensitiveDataLogging(); // Shows parameter values in logs
                
                // Optional: Enable detailed errors (Development only!)
                // options.EnableDetailedErrors(); // More detailed error messages
            });

            return services;
        }

        /// <summary>
        /// Registers repositories and Unit of Work
        /// 
        /// INTERVIEW NOTES - Repository Registration:
        /// - Scoped lifetime (same as DbContext)
        /// - Interface → Implementation mapping
        /// - Allows dependency injection in services
        /// - Easy to swap implementations for testing
        /// </summary>
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            // Register generic repository (not typically done, but showing for completeness)
            // services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            // Register specific repositories
            // INTERVIEW NOTES - AddScoped:
            // - IUserRepository → UserRepository
            // - When IUserRepository is requested, UserRepository is provided
            // - Scoped: Same instance within a request
            // - All code requesting IUserRepository in one request gets same instance
            services.AddScoped<IUserRepository, UserRepository>();

            // Register Unit of Work
            // INTERVIEW NOTES - Unit of Work Lifetime:
            // - Scoped: One per request
            // - Ensures all repositories in a request share same DbContext
            // - Transaction consistency
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }

        /// <summary>
        /// Registers business logic services
        /// 
        /// INTERVIEW NOTES - Service Layer Registration:
        /// - Business logic services
        /// - Depend on repositories/UnitOfWork
        /// - Scoped lifetime (typically)
        /// - Could be Transient if truly stateless
        /// </summary>
        public static IServiceCollection AddBusinessServices(this IServiceCollection services)
        {
            // Register user service
            services.AddScoped<IUserService, UserService>();

            // Additional services would be registered here:
            // services.AddScoped<IProductService, ProductService>();
            // services.AddScoped<IOrderService, OrderService>();

            return services;
        }

        /// <summary>
        /// Configures AutoMapper
        /// 
        /// INTERVIEW NOTES - AddAutoMapper:
        /// - Scans assemblies for Profile classes
        /// - Registers IMapper as Singleton
        /// - One mapper configuration for entire app
        /// - All mappings defined in Profile classes loaded at startup
        /// 
        /// INTERVIEW NOTES - typeof(MappingProfile).Assembly:
        /// - Gets assembly containing MappingProfile
        /// - AutoMapper scans that assembly for all Profile classes
        /// - Automatically finds and registers all mappings
        /// </summary>
        public static IServiceCollection AddAutoMapperConfiguration(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(MappingProfile).Assembly);

            return services;
        }

        /// <summary>
        /// Configures JWT authentication
        /// 
        /// INTERVIEW NOTES - Authentication vs Authorization:
        /// - Authentication: WHO you are (login, JWT token)
        /// - Authorization: WHAT you can do (roles, permissions)
        /// - Authentication comes first in middleware pipeline
        /// - [Authorize] attribute checks both
        /// 
        /// INTERVIEW NOTES - JWT Bearer Authentication:
        /// - Client sends: Authorization: Bearer {token}
        /// - Server validates token signature
        /// - Server reads claims from token
        /// - No database lookup for every request (stateless)
        /// - Fast and scalable
        /// </summary>
        public static IServiceCollection AddJwtAuthentication(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Bind JWT settings from appsettings.json
            // INTERVIEW NOTES - Configure<T>:
            // - Binds configuration section to strongly-typed class
            // - Allows injection of IOptions<JwtSettings>
            // - Type-safe access to configuration
            // - Can validate settings with data annotations
            var jwtSection = configuration.GetSection("JwtSettings");
            services.Configure<JwtSettings>(jwtSection);

            // Get JWT settings for authentication configuration
            var jwtSettings = jwtSection.Get<JwtSettings>();

            // Register JWT token generator
            services.AddScoped<JwtTokenGenerator>();

            // Configure JWT Bearer authentication
            // INTERVIEW NOTES - AddAuthentication:
            // - Registers authentication services
            // - DefaultAuthenticateScheme: How to authenticate requests
            // - DefaultChallengeScheme: How to challenge unauthenticated requests
            services.AddAuthentication(options =>
            {
                // INTERVIEW NOTES - Authentication Schemes:
                // - Scheme: Method of authentication (JWT, Cookies, OAuth, etc.)
                // - JWT Bearer is the scheme for API token authentication
                // - Default scheme means [Authorize] uses this automatically
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                // Configure JWT Bearer options
                // INTERVIEW NOTES - Token Validation Parameters:
                // - What to validate in incoming tokens
                // - Signature, Issuer, Audience, Lifetime
                // - All must be valid for authentication to succeed
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    // Validate the signing key (signature verification)
                    // INTERVIEW NOTES - Signature Validation:
                    // - Ensures token not tampered with
                    // - Server recreates signature using secret key
                    // - Compares with token signature
                    // - If match, token is authentic
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSettings?.SecretKey ?? "")),

                    // Validate the issuer (who created the token)
                    // INTERVIEW NOTES - Issuer Validation:
                    // - Ensures token created by our system
                    // - Prevents tokens from other systems being used
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings?.Issuer,

                    // Validate the audience (who can use the token)
                    // INTERVIEW NOTES - Audience Validation:
                    // - Ensures token intended for our API
                    // - Prevents tokens for other apps being used
                    ValidateAudience = true,
                    ValidAudience = jwtSettings?.Audience,

                    // Validate the token expiration
                    // INTERVIEW NOTES - Lifetime Validation:
                    // - Checks "exp" claim (expiration timestamp)
                    // - Rejects expired tokens
                    // - ClockSkew allows small time difference (default 5 min)
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero // No tolerance for expiration (strict)
                };
            });

            return services;
        }

        /// <summary>
        /// Configures CORS (Cross-Origin Resource Sharing)
        /// 
        /// INTERVIEW NOTES - What is CORS?:
        /// - Security feature enforced by browsers
        /// - Prevents JavaScript from one origin accessing resources from another origin
        /// - Origin = Protocol + Domain + Port (https://example.com:443)
        /// - Example: Website at app.com can't call API at api.com (different origins)
        /// - Server must explicitly allow cross-origin requests
        /// 
        /// INTERVIEW NOTES - Why CORS?:
        /// - Security: Prevents malicious websites from accessing your API
        /// - Scenario: Evil.com tries to call YourAPI.com with user's cookies
        /// - Without CORS, browser blocks the request
        /// - With CORS, server decides which origins are allowed
        /// 
        /// INTERVIEW NOTES - CORS Headers:
        /// - Access-Control-Allow-Origin: Which origins allowed
        /// - Access-Control-Allow-Methods: Which HTTP methods allowed
        /// - Access-Control-Allow-Headers: Which headers allowed
        /// - Access-Control-Allow-Credentials: Allow cookies/auth
        /// </summary>
        public static IServiceCollection AddCorsConfiguration(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", builder =>
                {
                    // INTERVIEW NOTES - Development CORS Policy:
                    // - AllowAnyOrigin: Accept requests from any domain
                    // - AllowAnyMethod: Accept GET, POST, PUT, DELETE, etc.
                    // - AllowAnyHeader: Accept any headers
                    // - WARNING: Too permissive for production!
                    
                    builder.AllowAnyOrigin()
                           .AllowAnyMethod()
                           .AllowAnyHeader();

                    // INTERVIEW NOTES - Production CORS Policy:
                    // - Specify exact origins:
                    // builder.WithOrigins("https://myapp.com", "https://admin.myapp.com")
                    //        .AllowAnyMethod()
                    //        .AllowAnyHeader()
                    //        .AllowCredentials(); // Allow cookies/auth headers
                    
                    // INTERVIEW NOTES - AllowCredentials:
                    // - Allows cookies and Authorization header
                    // - Cannot be used with AllowAnyOrigin (security)
                    // - Must specify exact origins when using credentials
                });

                // Production policy example:
                options.AddPolicy("ProductionPolicy", builder =>
                {
                    builder.WithOrigins("https://myapp.com")
                           .WithMethods("GET", "POST", "PUT", "DELETE")
                           .WithHeaders("Authorization", "Content-Type")
                           .AllowCredentials();
                });
            });

            return services;
        }
    }
}
