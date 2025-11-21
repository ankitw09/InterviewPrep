using AutoMapper;
using InterviewAPI.Business.Interfaces;
using InterviewAPI.Core.DTOs;
using InterviewAPI.Core.Interfaces;
using InterviewAPI.Core.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BCrypt.Net;

namespace InterviewAPI.Business.Services
{
    /// <summary>
    /// User Service Implementation - contains business logic for user operations
    /// 
    /// INTERVIEW NOTES - Service Layer Architecture:
    /// - Implements IUserService interface (Dependency Inversion Principle)
    /// - Depends on abstractions (IUnitOfWork, IMapper, ILogger), not concrete types
    /// - Constructor injection for all dependencies
    /// - All dependencies provided by DI container
    /// 
    /// INTERVIEW NOTES - Dependencies Explained:
    /// 1. IUnitOfWork: Data access and transaction management
    /// 2. IMapper: Entity ↔ DTO mapping (AutoMapper)
    /// 3. ILogger: Logging for debugging and monitoring
    /// 
    /// INTERVIEW NOTES - Why interfaces in constructor?
    /// - Testability: Can inject mocks for unit testing
    /// - Flexibility: Can swap implementations without changing service
    /// - Loose coupling: Service doesn't depend on concrete implementations
    /// - SOLID principles: Dependency Inversion (depend on abstractions)
    /// </summary>
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UserService> _logger;

        /// <summary>
        /// Constructor with dependency injection
        /// 
        /// INTERVIEW NOTES - Constructor Injection:
        /// - ASP.NET Core DI container resolves and injects dependencies
        /// - Null checks ensure valid dependencies (fail fast)
        /// - Dependencies are immutable (readonly) after construction
        /// </summary>
        public UserService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<UserService> logger)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Gets all users
        /// 
        /// INTERVIEW NOTES - Method Flow:
        /// 1. Log the operation (useful for debugging, monitoring)
        /// 2. Query repository for all users
        /// 3. Map entities to DTOs using AutoMapper
        /// 4. Return DTOs (excludes PasswordHash for security)
        /// 
        /// INTERVIEW NOTES - Logging Levels:
        /// - LogInformation: Normal operations (this case)
        /// - LogDebug: Detailed debugging info
        /// - LogWarning: Unexpected but handled situations
        /// - LogError: Errors and exceptions
        /// - LogCritical: Critical failures
        /// </summary>
        public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Fetching all users from database");

            // Get all users from repository
            var users = await _unitOfWork.Users.GetAllAsync(cancellationToken);

            // Map entities to DTOs (excludes PasswordHash)
            var userDtos = _mapper.Map<IEnumerable<UserResponseDto>>(users);

            _logger.LogInformation("Successfully retrieved {Count} users", ((ICollection<UserResponseDto>)userDtos).Count);

            return userDtos;
        }

        /// <summary>
        /// Registers a new user
        /// 
        /// INTERVIEW NOTES - Registration Business Logic:
        /// 1. Check if email already exists (business validation)
        /// 2. Hash password using BCrypt (security requirement)
        /// 3. Map DTO to entity
        /// 4. Save to database
        /// 5. Return success response with user details
        /// 
        /// INTERVIEW NOTES - Error Handling:
        /// - Throws InvalidOperationException if email exists
        /// - Controller catches and returns appropriate HTTP status
        /// - Alternative: Return Result<T> pattern (success/failure object)
        /// - Logs errors for troubleshooting
        /// </summary>
        public async Task<UserResponseDto> RegisterAsync(UserRegisterDto registerDto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Attempting to register user with email: {Email}", registerDto.Email);

            // Business Rule: Check if email already exists
            // INTERVIEW NOTES - Early Validation:
            // - Validate before any expensive operations
            // - Prevents duplicate accounts
            // - Provides clear error message to user
            var emailExists = await _unitOfWork.Users.UserExistsAsync(registerDto.Email, cancellationToken);
            if (emailExists)
            {
                _logger.LogWarning("Registration failed: Email {Email} already exists", registerDto.Email);
                throw new InvalidOperationException($"User with email '{registerDto.Email}' already exists");
            }

            // Hash the password using BCrypt
            // INTERVIEW NOTES - BCrypt Password Hashing:
            // - Industry-standard hashing algorithm
            // - Automatically includes salt (prevents rainbow table attacks)
            // - Work factor: Number of iterations (default 11, can be adjusted)
            // - Higher work factor = slower but more secure
            // - Intentionally slow to prevent brute force attacks
            // - One-way hash: Cannot reverse to get original password
            // - Verify using BCrypt.Verify(plaintext, hash)
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password, workFactor: 12);
            
            _logger.LogDebug("Password hashed successfully for user {Email}", registerDto.Email);

            // Map DTO to Entity
            // INTERVIEW NOTES - Mapping:
            // - AutoMapper copies matching properties
            // - Id, PasswordHash, CreatedDate ignored (handled separately)
            var user = _mapper.Map<User>(registerDto);
            user.PasswordHash = passwordHash; // Set hashed password
            // CreatedDate will be set by database default (GETUTCDATE())

            // Save to database via repository
            // INTERVIEW NOTES - Repository Pattern:
            // - AddAsync marks entity as "Added"
            // - SaveChangesAsync commits to database
            // - User.Id populated after SaveChanges (identity column)
            await _unitOfWork.Users.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User registered successfully with ID: {UserId}", user.Id);

            // Map entity back to response DTO (excludes password hash)
            var result = _mapper.Map<UserResponseDto>(user);

            return result;
        }

        /// <summary>
        /// Validates user credentials for login
        /// 
        /// INTERVIEW NOTES - Authentication Flow:
        /// 1. Look up user by email
        /// 2. If not found, return null (don't reveal email doesn't exist)
        /// 3. Verify password hash using BCrypt.Verify
        /// 4. If password wrong, return null
        /// 5. If valid, return user details for JWT token generation
        /// 
        /// INTERVIEW NOTES - Security Best Practices:
        /// - Don't reveal if email exists (prevents account enumeration)
        /// - Use constant-time comparison (BCrypt.Verify handles this)
        /// - Log authentication attempts (security monitoring)
        /// - Don't log passwords or detailed failure reasons
        /// - Return same error for "user not found" vs "wrong password"
        /// 
        /// INTERVIEW NOTES - BCrypt.Verify:
        /// - Compares plain text password with stored hash
        /// - Internally hashes input with stored salt
        /// - Constant-time comparison (prevents timing attacks)
        /// - Returns true if match, false otherwise
        /// </summary>
        public async Task<UserResponseDto?> ValidateUserAsync(UserLoginDto loginDto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Validating credentials for user: {Email}", loginDto.Email);

            // Find user by email
            var user = await _unitOfWork.Users.GetByEmailAsync(loginDto.Email, cancellationToken);

            // If user not found, return null
            if (user == null)
            {
                _logger.LogWarning("Login attempt failed: User {Email} not found", loginDto.Email);
                return null; // Don't reveal that email doesn't exist
            }

            // Verify password hash
            // INTERVIEW NOTES - Password Verification:
            // - BCrypt.Verify(plaintext, hash) compares securely
            // - Handles salt extraction automatically
            // - Constant-time to prevent timing attacks
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash);

            if (!isPasswordValid)
            {
                _logger.LogWarning("Login attempt failed: Invalid password for user {Email}", loginDto.Email);
                return null; // Don't reveal which part failed (email or password)
            }

            _logger.LogInformation("User {Email} validated successfully", loginDto.Email);

            // Return user details (password excluded) for JWT generation
            return _mapper.Map<UserResponseDto>(user);
        }

        /// <summary>
        /// Gets a user by their ID
        /// 
        /// INTERVIEW NOTES - Use Cases:
        /// - Profile viewing
        /// - Verifying JWT claims (check if user still exists)
        /// - Admin user management
        /// </summary>
        public async Task<UserResponseDto?> GetUserByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Fetching user by ID: {UserId}", id);

            var user = await _unitOfWork.Users.GetByIdAsync(id, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("User with ID {UserId} not found", id);
                return null;
            }

            return _mapper.Map<UserResponseDto>(user);
        }

        // Additional business methods could be implemented here:
        
        // public async Task<bool> UpdateUserProfileAsync(int id, UserUpdateDto updateDto)
        // {
        //     var user = await _unitOfWork.Users.GetByIdAsync(id);
        //     if (user == null) return false;
        //     
        //     _mapper.Map(updateDto, user); // Update existing entity
        //     _unitOfWork.Users.Update(user);
        //     await _unitOfWork.SaveChangesAsync();
        //     return true;
        // }

        // public async Task<bool> ChangePasswordAsync(int id, string oldPassword, string newPassword)
        // {
        //     var user = await _unitOfWork.Users.GetByIdAsync(id);
        //     if (user == null) return false;
        //     
        //     // Verify old password
        //     if (!BCrypt.Net.BCrypt.Verify(oldPassword, user.PasswordHash))
        //         return false;
        //     
        //     // Hash and set new password
        //     user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword, 12);
        //     _unitOfWork.Users.Update(user);
        //     await _unitOfWork.SaveChangesAsync();
        //     return true;
        // }
    }
}
