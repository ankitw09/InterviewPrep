using InterviewAPI.Core.Interfaces;
using InterviewAPI.Core.Models;
using InterviewAPI.DataAccess.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace InterviewAPI.DataAccess.Repositories
{
    /// <summary>
    /// User Repository Implementation
    /// 
    /// INTERVIEW NOTES - Specific Repository Pattern:
    /// - Inherits from generic Repository<User> for common operations
    /// - Implements IUserRepository for user-specific methods
    /// - Combines reusability with customization
    /// - Base class provides CRUD, this adds domain-specific queries
    /// 
    /// INTERVIEW NOTES - Inheritance Benefits:
    /// - Don't repeat GetAll, GetById, Add, Update, Delete
    /// - Only implement what's unique to User
    /// - Maintains consistent interface across all repositories
    /// - Easy to add new entity repositories
    /// </summary>
    public class UserRepository : Repository<User>, IUserRepository
    {
        /// <summary>
        /// Constructor
        /// 
        /// INTERVIEW NOTES - Base Constructor:
        /// - Passes DbContext to base Repository<User> constructor
        /// - Base class initializes _context and _dbSet
        /// - This class can access protected members from base
        /// </summary>
        /// <param name="context">The database context</param>
        public UserRepository(ApplicationDbContext context) : base(context)
        {
            // Base constructor handles initialization
        }

        /// <summary>
        /// Gets a user by email address
        /// 
        /// INTERVIEW NOTES - Domain-Specific Method:
        /// - Email is unique identifier in our domain (besides ID)
        /// - Used for login and duplicate checking
        /// - Could use base.FirstOrDefaultAsync(u => u.Email == email)
        /// - But explicit method is clearer and more testable
        /// 
        /// INTERVIEW NOTES - AsNoTracking:
        /// - Typically used for read-only queries
        /// - Skips change tracking overhead
        /// - Better performance for queries
        /// - Not needed if you plan to modify the entity
        /// - Here we track because login might lead to updates (last login time, etc.)
        /// </summary>
        /// <param name="email">User's email address</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>User if found, null otherwise</returns>
        public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
            
            // Alternative with AsNoTracking for read-only:
            // return await _dbSet
            //     .AsNoTracking()
            //     .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
        }

        /// <summary>
        /// Checks if a user with the given email exists
        /// 
        /// INTERVIEW NOTES - Existence Check Optimization:
        /// - AnyAsync is more efficient than GetByEmailAsync != null
        /// - Stops at first match (doesn't load entire entity)
        /// - SQL: SELECT CASE WHEN EXISTS (SELECT 1 FROM Users WHERE Email = @email)
        /// - No change tracking overhead
        /// - Returns boolean for simpler business logic
        /// 
        /// INTERVIEW NOTES - Use Case:
        /// - Registration: Check if email already registered
        /// - Prevents duplicate accounts
        /// - Returns meaningful error to user
        /// </summary>
        /// <param name="email">Email to check</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if user exists, false otherwise</returns>
        public async Task<bool> UserExistsAsync(string email, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(u => u.Email == email, cancellationToken);
        }

        // Additional user-specific methods could be added here:

        /// <summary>
        /// Gets users by country (example of additional query)
        /// 
        /// INTERVIEW NOTES - Commented Example:
        /// - Shows how to add more domain-specific queries
        /// - Follows same pattern: use _dbSet, return specific results
        /// - Could add to interface if needed
        /// </summary>
        // public async Task<IEnumerable<User>> GetUsersByCountryAsync(string country, CancellationToken cancellationToken = default)
        // {
        //     return await _dbSet
        //         .Where(u => u.Country == country)
        //         .ToListAsync(cancellationToken);
        // }

        /// <summary>
        /// Gets count of users by profession (example of aggregation)
        /// </summary>
        // public async Task<int> GetUserCountByProfessionAsync(string profession, CancellationToken cancellationToken = default)
        // {
        //     return await _dbSet
        //         .CountAsync(u => u.Profession == profession, cancellationToken);
        // }

        /// <summary>
        /// Gets recently registered users (example with ordering and paging)
        /// </summary>
        // public async Task<IEnumerable<User>> GetRecentlyRegisteredUsersAsync(int count, CancellationToken cancellationToken = default)
        // {
        //     return await _dbSet
        //         .OrderByDescending(u => u.CreatedDate)
        //         .Take(count)
        //         .AsNoTracking() // Read-only query
        //         .ToListAsync(cancellationToken);
        // }
    }
}
