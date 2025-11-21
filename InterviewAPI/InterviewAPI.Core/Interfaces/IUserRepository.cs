using InterviewAPI.Core.Models;
using System.Threading;
using System.Threading.Tasks;

namespace InterviewAPI.Core.Interfaces
{
    /// <summary>
    /// User-specific repository interface extending generic repository
    /// 
    /// INTERVIEW NOTES - Why extend generic repository?
    /// - Generic repository provides common operations (CRUD)
    /// - Specific repositories add domain-specific methods
    /// - Keeps code DRY (Don't Repeat Yourself)
    /// - Example: GetByEmailAsync is specific to User entity
    /// 
    /// INTERVIEW NOTES - Interface Segregation Principle:
    /// - Part of SOLID principles
    /// - Clients shouldn't depend on methods they don't use
    /// - IUserRepository only adds User-specific operations
    /// - Business layer can depend on IUserRepository without knowing implementation
    /// </summary>
    public interface IUserRepository : IRepository<User>
    {
        /// <summary>
        /// Gets a user by their email address
        /// 
        /// INTERVIEW NOTES:
        /// - Email is unique in our system (used for login)
        /// - More semantic than Find(u => u.Email == email)
        /// - Encapsulates the query logic in data layer
        /// - Returns null if user not found
        /// </summary>
        /// <param name="email">User's email address</param>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        /// <returns>User if found, null otherwise</returns>
        Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

        /// <summary>
        /// Checks if a user with given email exists
        /// 
        /// INTERVIEW NOTES:
        /// - Used for duplicate email validation during registration
        /// - More efficient than GetByEmailAsync when you don't need the entity
        /// - Translates to SQL: SELECT CASE WHEN EXISTS (SELECT 1 FROM Users WHERE Email = @email)
        /// - Returns boolean for simpler business logic
        /// </summary>
        /// <param name="email">Email to check</param>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        /// <returns>True if user exists, false otherwise</returns>
        Task<bool> UserExistsAsync(string email, CancellationToken cancellationToken = default);

        // Future user-specific methods can be added here:
        // - Task<IEnumerable<User>> GetUsersByCountryAsync(string country)
        // - Task<IEnumerable<User>> GetUsersByProfessionAsync(string profession)
        // - Task<int> GetUserCountAsync()
        // etc.
    }
}
