using System.ComponentModel.DataAnnotations;

namespace InterviewAPI.Core.DTOs
{
    /// <summary>
    /// Data Transfer Object for user registration requests
    /// 
    /// INTERVIEW NOTES - What is a DTO?
    /// - DTO (Data Transfer Object) is a design pattern used to transfer data between layers
    /// - DTOs decouple the API contract from the database schema
    /// - Benefits:
    ///   1. Security: Exclude sensitive fields (e.g., PasswordHash, Id)
    ///   2. Validation: Add attributes specific to user input
    ///   3. Flexibility: API can change without affecting database schema
    ///   4. Over/Under posting prevention: Only accept fields we want
    /// 
    /// INTERVIEW NOTES - Why separate DTOs from Entities?
    /// - Entity models represent database structure (EF Core tracks these)
    /// - DTOs represent API contracts (what clients send/receive)
    /// - Changes to database don't force API changes and vice versa
    /// - DTOs can combine data from multiple entities
    /// - DTOs prevent mass assignment vulnerabilities
    /// </summary>
    public class UserRegisterDto
    {
        /// <summary>
        /// User's first name
        /// 
        /// INTERVIEW NOTES - Validation Attributes:
        /// - [Required]: This field is mandatory (returns 400 Bad Request if missing)
        /// - [StringLength]: Limits min/max characters (prevents database overflow)
        /// - ASP.NET Core automatically validates these before the controller action runs
        /// - If validation fails, ModelState.IsValid will be false
        /// </summary>
        [Required(ErrorMessage = "First name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "First name must be between 2 and 100 characters")]
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// User's last name
        /// </summary>
        [Required(ErrorMessage = "Last name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Last name must be between 2 and 100 characters")]
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// User's email address (used for login)
        /// 
        /// INTERVIEW NOTES - Email Validation:
        /// - [EmailAddress]: Validates email format using regex
        /// - Custom error messages improve user experience
        /// - Backend validation is essential (never trust client-side validation alone)
        /// </summary>
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(200, ErrorMessage = "Email cannot exceed 200 characters")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// User's password (plain text, will be hashed before storage)
        /// 
        /// INTERVIEW NOTES - Password Handling:
        /// - This field receives plain text password from client (HTTPS required!)
        /// - The password is NEVER stored in plain text
        /// - Business layer hashes it using BCrypt before saving
        /// - BCrypt automatically includes salt, preventing rainbow table attacks
        /// - MinimumLength enforces password strength policy
        /// </summary>
        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 100 characters")]
        [DataType(DataType.Password)] // Hints to UI frameworks to use password input
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// User's country
        /// </summary>
        [Required(ErrorMessage = "Country is required")]
        [StringLength(100, ErrorMessage = "Country cannot exceed 100 characters")]
        public string Country { get; set; } = string.Empty;

        /// <summary>
        /// User's mobile number
        /// 
        /// INTERVIEW NOTES - Phone Validation:
        /// - [Phone]: Basic phone format validation
        /// - You could add regex for specific formats (e.g., US format)
        /// - Consider international formats (country codes, etc.)
        /// </summary>
        [Required(ErrorMessage = "Mobile number is required")]
        [Phone(ErrorMessage = "Invalid mobile number format")]
        [StringLength(20, ErrorMessage = "Mobile number cannot exceed 20 characters")]
        public string MobileNo { get; set; } = string.Empty;

        /// <summary>
        /// User's profession or occupation
        /// </summary>
        [Required(ErrorMessage = "Profession is required")]
        [StringLength(100, ErrorMessage = "Profession cannot exceed 100 characters")]
        public string Profession { get; set; } = string.Empty;
    }
}
