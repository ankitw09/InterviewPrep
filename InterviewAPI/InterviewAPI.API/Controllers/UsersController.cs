using InterviewAPI.Business.Interfaces;
using InterviewAPI.Core.DTOs;
using InterviewAPI.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace InterviewAPI.API.Controllers
{
    /// <summary>
    /// Users Controller - handles user-related HTTP requests
    /// 
    /// INTERVIEW NOTES - Controllers in ASP.NET Core:
    /// - Entry point for HTTP requests
    /// - Inherits from ControllerBase (API) or Controller (MVC with views)
    /// - Methods (actions) map to HTTP endpoints
    /// - Action results define HTTP response (status code, body, headers)
    /// - Dependency injection via constructor
    /// 
    /// INTERVIEW NOTES - [ApiController] Attribute:
    /// - Automatic HTTP 400 responses for model validation errors
    /// - Automatic binding source inference ([FromBody], [FromRoute], etc.)
    /// - Multipart/form-data request inference
    /// - Problem details for error responses
    /// - Makes building REST APIs easier
    /// 
    /// INTERVIEW NOTES - [Route] Attribute:
    /// - Defines URL pattern for controller
    /// - [controller] token replaced with "Users" (controller name without "Controller" suffix)
    /// - Results in: /api/users
    /// - Can use literal route: [Route("api/users")] (same result)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly JwtTokenGenerator _jwtTokenGenerator;

        /// <summary>
        /// Constructor with dependency injection
        /// 
        /// INTERVIEW NOTES - Controller Constructor Injection:
        /// - ASP.NET Core automatically injects registered services
        /// - Services registered in Program.cs/ServiceExtensions
        /// - New controller instance per request
        /// - Dependencies are immutable (readonly)
        /// </summary>
        public UsersController(
            IUserService userService,
            JwtTokenGenerator jwtTokenGenerator)
        {
            _userService = userService;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        /// <summary>
        /// Gets all users
        /// 
        /// INTERVIEW NOTES - HTTP GET:
        /// - Idempotent: Same request returns same result
        /// - Safe: Doesn't modify server state
        /// - Cacheable
        /// - No request body
        /// - Parameters in URL (query string or route)
        /// 
        /// INTERVIEW NOTES - [HttpGet] Attribute:
        /// - Maps this method to HTTP GET requests
        /// - Route: GET /api/users
        /// - Can specify route template: [HttpGet("active")] → GET /api/users/active
        /// 
        /// INTERVIEW NOTES - IActionResult:
        /// - Interface representing HTTP response
        /// - Allows returning different response types
        /// - OK (200), NotFound (404), BadRequest (400), etc.
        /// - Decouples controller logic from response format
        /// 
        /// INTERVIEW NOTES - ActionResult<T>:
        /// - Strongly-typed action result
        /// - Returns either specific type T or IActionResult
        /// - Better IntelliSense and compile-time checking
        /// - Example: return user; (implicit conversion to OK)
        /// - Or: return NotFound();
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetAllUsers(
            CancellationToken cancellationToken = default)
        {
            // INTERVIEW NOTES - CancellationToken:
            // - Allows canceling async operations
            // - If user closes browser/refreshes, request is canceled
            // - Prevents wasted server resources
            // - Automatically passed by ASP.NET Core
            // - Passed down to service → repository → EF Core

            var users = await _userService.GetAllUsersAsync(cancellationToken);

            // INTERVIEW NOTES - Ok() Method:
            // - Returns HTTP 200 OK with response body
            // - Serializes users to JSON automatically
            // - Content-Type: application/json
            // - Helper method from ControllerBase
            return Ok(users);

            // INTERVIEW NOTES - Other Response Methods:
            // - NotFound() → 404
            // - BadRequest() → 400
            // - Created() → 201 (with Location header)
            // - NoContent() → 204 (no response body)
            // - Unauthorized() → 401
            // - Forbid() → 403
        }

        /// <summary>
        /// Registers a new user
        /// 
        /// INTERVIEW NOTES - HTTP POST:
        /// - Not idempotent: Multiple requests create multiple resources
        /// - Not safe: Modifies server state
        /// - Not cacheable
        /// - Has request body (JSON)
        /// - Returns 201 Created with Location header (best practice)
        /// 
        /// INTERVIEW NOTES - [FromBody] Attribute:
        /// - Binds request body to parameter
        /// - Automatic with [ApiController] (inferred)
        /// - Deserializes JSON to DTO
        /// - Validates model (Data Annotations)
        /// - Returns 400 if validation fails (automatic with [ApiController])
        /// </summary>
        [HttpPost("register")]
        public async Task<ActionResult<UserResponseDto>> Register(
            [FromBody] UserRegisterDto registerDto,
            CancellationToken cancellationToken = default)
        {
            // INTERVIEW NOTES - Model Validation:
            // - [ApiController] automatically validates model
            // - If validation fails, returns 400 with error details
            // - No need to check ModelState.IsValid manually
            // - Validation attributes in DTO: [Required], [StringLength], etc.

            // INTERVIEW NOTES - Try-Catch in Controllers:
            // - Normally not needed (global exception middleware handles it)
            // - Can catch specific business exceptions for custom responses
            // - This example shows how to handle specific exceptions
            try
            {
                var result = await _userService.RegisterAsync(registerDto, cancellationToken);

                // INTERVIEW NOTES - CreatedAtAction:
                // - Returns HTTP 201 Created
                // - Includes Location header: /api/users/{id}
                // - First param: Action name to get the created resource
                // - Second param: Route values for that action
                // - Third param: Response body
                // - Best practice for POST that creates a resource
                return CreatedAtAction(
                    nameof(GetUserById),
                    new { id = result.Id },
                    result);
            }
            catch (InvalidOperationException ex)
            {
                // INTERVIEW NOTES - BadRequest with Message:
                // - Returns HTTP 400 with custom error message
                // - Specific business rule violations
                // - Example: Email already exists
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Logs in a user and returns JWT token
        /// 
        /// INTERVIEW NOTES - Login Flow:
        /// 1. Receive credentials (email, password)
        /// 2. Validate credentials via service
        /// 3. Generate JWT token if valid
        /// 4. Return token to client
        /// 5. Client stores token (memory, localStorage, cookie)
        /// 6. Client sends token in subsequent requests (Authorization: Bearer {token})
        /// </summary>
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDto>> Login(
            [FromBody] UserLoginDto loginDto,
            CancellationToken cancellationToken = default)
        {
            // Validate credentials
            var user = await _userService.ValidateUserAsync(loginDto, cancellationToken);

            // INTERVIEW NOTES - Authentication vs Authorization:
            // - Authentication: Verify user identity (who you are)
            // - Authorization: Check permissions (what you can do)
            // - Login is authentication
            // - [Authorize] checks authorization

            if (user == null)
            {
                // INTERVIEW NOTES - Unauthorized() vs UnauthorizedObjectResult:
                // - Unauthorized() → 401 with no body
                // - UnauthorizedObjectResult → 401 with custom body
                // - 401: Authentication failed
                // - 403 (Forbidden): Authenticated but not authorized
                return Unauthorized(new { message = "Invalid email or password" });
            }

            // Generate JWT token
            // INTERVIEW NOTES - JWT Token Generation:
            // - Create token with user claims
            // - Sign with secret key
            // - Return to client
            // - Client stores and sends with each request
            var token = _jwtTokenGenerator.GenerateToken(user);

            // Return token and user info
            var response = new LoginResponseDto
            {
                Token = token,
                User = user
            };

            return Ok(response);
        }

        /// <summary>
        /// Gets a user by ID (protected endpoint example)
        /// 
        /// INTERVIEW NOTES - [Authorize] Attribute:
        /// - Requires authentication
        /// - Returns 401 if no token provided
        /// - Returns 401 if token invalid/expired
        /// - Can specify roles: [Authorize(Roles = "Admin")]
        /// - Can specify policies: [Authorize(Policy = "MinimumAge")]
        /// 
        /// INTERVIEW NOTES - Route Parameters:
        /// - {id} in route template is route parameter
        /// - Automatically bound to method parameter
        /// - Type conversion automatic (string to int)
        /// - Returns 400 if conversion fails
        /// </summary>
        [HttpGet("{id}")]
        [Authorize] // This endpoint requires authentication
        public async Task<ActionResult<UserResponseDto>> GetUserById(
            int id,
            CancellationToken cancellationToken = default)
        {
            // INTERVIEW NOTES - User Property:
            // - Available in controller via User property
            // - ClaimsPrincipal containing user claims from JWT
            // - Access claims: User.FindFirst(ClaimTypes.NameIdentifier)
            // - Check roles: User.IsInRole("Admin")
            // - Available only if [Authorize] applied

            var user = await _userService.GetUserByIdAsync(id, cancellationToken);

            if (user == null)
            {
                // INTERVIEW NOTES - NotFound():
                // - Returns HTTP 404 Not Found
                // - Indicates resource doesn't exist
                // - Can include error message: NotFound(new { message = "User not found" })
                return NotFound();
            }

            return Ok(user);
        }

        // Additional endpoints that could be implemented:

        /// <summary>
        /// Updates user profile (example of PUT)
        /// 
        /// INTERVIEW NOTES - PUT vs PATCH:
        /// - PUT: Replace entire resource
        /// - PATCH: Update specific fields
        /// - PUT requires all fields, PATCH only changed fields
        /// - PUT is idempotent, PATCH can be
        /// </summary>
        // [HttpPut("{id}")]
        // [Authorize]
        // public async Task<IActionResult> UpdateUser(int id, [FromBody] UserUpdateDto updateDto)
        // {
        //     var result = await _userService.UpdateUserAsync(id, updateDto);
        //     if (!result) return NotFound();
        //     return NoContent(); // 204 No Content (success with no response body)
        // }

        /// <summary>
        /// Deletes a user (example of DELETE)
        /// 
        /// INTERVIEW NOTES - DELETE:
        /// - Removes resource
        /// - Idempotent: Multiple deletes have same effect
        /// - Returns 204 No Content or 200 OK
        /// - Consider soft delete in production
        /// </summary>
        // [HttpDelete("{id}")]
        // [Authorize(Roles = "Admin")] // Only admins can delete
        // public async Task<IActionResult> DeleteUser(int id)
        // {
        //     var result = await _userService.DeleteUserAsync(id);
        //     if (!result) return NotFound();
        //     return NoContent();
        // }
    }
}
