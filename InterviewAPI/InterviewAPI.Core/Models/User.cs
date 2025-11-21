using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InterviewAPI.Core.Models
{
    /// <summary>
    /// User entity model representing the Users table in the database.
    /// 
    /// INTERVIEW NOTES:
    /// - This is a POCO (Plain Old CLR Object) entity class used by Entity Framework
    /// - Annotations like [Table], [Key], [Column] specify database mapping
    /// - Entity Framework will track changes to instances of this class
    /// - This model contains the database schema including PasswordHash (sensitive data)
    /// - Use DTOs (Data Transfer Objects) for API responses to avoid exposing sensitive fields
    /// </summary>
    [Table("Users")] // Maps this class to the "Users" table in the database
    public class User
    {
        /// <summary>
        /// Primary key for the User entity
        /// 
        /// INTERVIEW NOTES:
        /// - [Key] attribute marks this as the primary key
        /// - [DatabaseGenerated(DatabaseGeneratedOption.Identity)] means the database auto-generates this value
        /// - SQL Server will use IDENTITY(1,1) for auto-increment
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// User's first name
        /// 
        /// INTERVIEW NOTES:
        /// - [Required] enforces NOT NULL constraint in database
        /// - [MaxLength(100)] sets the VARCHAR(100) constraint
        /// - [Column("FirstName")] explicitly maps to database column name
        /// </summary>
        [Required]
        [MaxLength(100)]
        [Column("FirstName")]
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// User's last name
        /// </summary>
        [Required]
        [MaxLength(100)]
        [Column("LastName")]
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// User's email address - used for login
        /// 
        /// INTERVIEW NOTES:
        /// - Email is unique (enforced by database index)
        /// - Used as the username for authentication
        /// - Should be validated for proper email format
        /// </summary>
        [Required]
        [MaxLength(200)]
        [EmailAddress] // Validates email format
        [Column("Email")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// User's country
        /// </summary>
        [Required]
        [MaxLength(100)]
        [Column("Country")]
        public string Country { get; set; } = string.Empty;

        /// <summary>
        /// User's mobile number
        /// 
        /// INTERVIEW NOTES:
        /// - Stored as string to preserve formatting (e.g., +1-555-1234)
        /// - Can include country codes and special characters
        /// </summary>
        [Required]
        [MaxLength(20)]
        [Column("MobileNo")]
        public string MobileNo { get; set; } = string.Empty;

        /// <summary>
        /// User's profession or occupation
        /// </summary>
        [Required]
        [MaxLength(100)]
        [Column("Profession")]
        public string Profession { get; set; } = string.Empty;

        /// <summary>
        /// Hashed password for security
        /// 
        /// INTERVIEW NOTES:
        /// - NEVER store plain text passwords
        /// - This field stores the BCrypt hashed version of the password
        /// - BCrypt includes salt automatically, making rainbow table attacks ineffective
        /// - This field should NEVER be included in API responses (use DTOs to exclude it)
        /// </summary>
        [Required]
        [MaxLength(500)] // BCrypt hashes are ~60 characters, but we allow extra space
        [Column("PasswordHash")]
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// Timestamp when the user account was created
        /// 
        /// INTERVIEW NOTES:
        /// - Useful for audit trails and analytics
        /// - Default value set in database to GETUTCDATE()
        /// - Using UTC ensures consistency across time zones
        /// </summary>
        [Required]
        [Column("CreatedDate")]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
