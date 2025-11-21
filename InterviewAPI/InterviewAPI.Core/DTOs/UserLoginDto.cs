using System.ComponentModel.DataAnnotations;

namespace InterviewAPI.Core.DTOs
{
    /// <summary>
    /// Data Transfer Object for user login requests
    /// 
    /// INTERVIEW NOTES:
    /// - Minimal DTO with only fields needed for authentication
    /// - Separate from registration DTO for single responsibility principle
    /// - Smaller payload = better performance
    /// - Clear API contract for login endpoint
    /// </summary>
    public class UserLoginDto
    {
        /// <summary>
        /// User's email address (username for login)
        /// 
        /// INTERVIEW NOTES:
        /// - Email serves as the unique identifier for authentication
        /// - Validated for proper email format
        /// </summary>
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// User's password (plain text, validated against hash)
        /// 
        /// INTERVIEW NOTES - Authentication Flow:
        /// 1. User sends email + password (plain text) over HTTPS
        /// 2. Server retrieves user by email from database
        /// 3. Server compares submitted password with stored hash using BCrypt.Verify()
        /// 4. If match, generate JWT token and return to client
        /// 5. Client includes JWT in Authorization header for subsequent requests
        /// </summary>
        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
