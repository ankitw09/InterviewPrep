namespace InterviewAPI.Core.DTOs
{
    /// <summary>
    /// Data Transfer Object for user responses
    /// 
    /// INTERVIEW NOTES - Response DTOs:
    /// - Used for API responses (GET endpoints, after registration, etc.)
    /// - Excludes sensitive data like PasswordHash
    /// - Includes only data the client needs to display
    /// - Never expose internal database IDs if not needed (security)
    /// - In this case, we include Id as it might be useful for client-side operations
    /// </summary>
    public class UserResponseDto
    {
        /// <summary>
        /// Unique identifier for the user
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// User's first name
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// User's last name
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// User's email address
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// User's country
        /// </summary>
        public string Country { get; set; } = string.Empty;

        /// <summary>
        /// User's mobile number
        /// </summary>
        public string MobileNo { get; set; } = string.Empty;

        /// <summary>
        /// User's profession
        /// </summary>
        public string Profession { get; set; } = string.Empty;

        /// <summary>
        /// When the user account was created
        /// </summary>
        public DateTime CreatedDate { get; set; }

        // NOTE: PasswordHash is intentionally NOT included here for security
        // NEVER expose password hashes in API responses
    }
}
