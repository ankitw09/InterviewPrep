using InterviewAPI.Core.DTOs;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace InterviewAPI.Business.Interfaces
{
    /// <summary>
    /// User Service Interface - defines business logic operations for users
    /// 
    /// INTERVIEW NOTES - Service Layer Purpose:
    /// - Contains business logic and rules
    /// - Sits between Controllers (API layer) and Repositories (Data layer)
    /// - Coordinates multiple repository operations
    /// - Implements validation, authorization, and business rules
    /// - Returns DTOs (not entities) to maintain separation
    /// 
    /// INTERVIEW NOTES - Why Service Layer?:
    /// - Controllers should be thin (just routing and model binding)
    /// - Business logic should be testable without HTTP context
    /// - Service can be reused by multiple consumers (Web API, gRPC, SignalR)
    /// - Keeps business rules centralized
    /// - Single Responsibility: Controller routes, Service implements business logic
    /// 
    /// INTERVIEW NOTES - Service vs Repository:
    /// - Repository: Data access only (CRUD operations)
    /// - Service: Business logic (validation, transformation, coordination)
    /// - Example flow:
    ///   Controller → Service → Repository → Database
    ///   Database → Repository → Service (mapping) → Controller → Client
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Gets all users
        /// 
        /// INTERVIEW NOTES:
        /// - Returns DTOs, not entities (security: no password hash)
        /// - Service maps Entity → DTO using AutoMapper
        /// - Async for scalability
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>List of user response DTOs</returns>
        Task<IEnumerable<UserResponseDto>> GetAllUsersAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Registers a new user
        /// 
        /// INTERVIEW NOTES - Registration Flow:
        /// 1. Validate input (email format, etc.) - already done by model validation
        /// 2. Check if email already exists (business rule)
        /// 3. Hash password using BCrypt (security)
        /// 4. Map DTO → Entity
        /// 5. Save to database via repository
        /// 6. Map Entity → Response DTO
        /// 7. Return DTO to controller
        /// </summary>
        /// <param name="registerDto">Registration data from client</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Registered user details (without password)</returns>
        Task<UserResponseDto> RegisterAsync(UserRegisterDto registerDto, CancellationToken cancellationToken = default);

        /// <summary>
        /// Validates user credentials and returns user if valid
        /// 
        /// INTERVIEW NOTES - Authentication Flow:
        /// 1. Find user by email
        /// 2. If not found, return null (authentication failed)
        /// 3. Verify password hash using BCrypt.Verify
        /// 4. If password doesn't match, return null
        /// 5. If valid, return user details for JWT generation
        /// 
        /// INTERVIEW NOTES - Security Consideration:
        /// - Don't reveal if email exists (prevents enumeration attacks)
        /// - Return same error for "user not found" and "wrong password"
        /// - Example: "Invalid email or password" (don't say which is wrong)
        /// </summary>
        /// <param name="loginDto">Login credentials from client</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>User details if credentials valid, null otherwise</returns>
        Task<UserResponseDto?> ValidateUserAsync(UserLoginDto loginDto, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets a user by their ID
        /// 
        /// INTERVIEW NOTES:
        /// - Useful for profile viewing, JWT claim verification, etc.
        /// - Returns DTO (not entity)
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>User details if found, null otherwise</returns>
        Task<UserResponseDto?> GetUserByIdAsync(int id, CancellationToken cancellationToken = default);

        // Additional business operations could be defined here:
        // Task<bool> UpdateUserProfileAsync(int id, UserUpdateDto updateDto);
        // Task<bool> ChangePasswordAsync(int id, ChangePasswordDto passwordDto);
        // Task<bool> DeleteUserAsync(int id);
        // Task<IEnumerable<UserResponseDto>> SearchUsersAsync(string searchTerm);
    }
}
