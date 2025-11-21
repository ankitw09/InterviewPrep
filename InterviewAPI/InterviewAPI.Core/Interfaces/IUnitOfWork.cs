using System;
using System.Threading;
using System.Threading.Tasks;

namespace InterviewAPI.Core.Interfaces
{
    /// <summary>
    /// Unit of Work Interface
    /// 
    /// INTERVIEW NOTES - Unit of Work Pattern:
    /// - Maintains a list of objects affected by a business transaction
    /// - Coordinates writing out changes and resolves concurrency problems
    /// - Benefits:
    ///   1. Transaction Management: All changes commit or rollback together
    ///   2. Single SaveChanges: One database round-trip for multiple operations
    ///   3. Consistency: Ensures data integrity across multiple repositories
    ///   4. Testability: Easy to mock for unit tests
    /// 
    /// INTERVIEW NOTES - UoW vs Repository:
    /// - Repository: Handles queries for a single entity type
    /// - Unit of Work: Manages transactions across multiple repositories
    /// - Example flow:
    ///   1. Begin transaction (implicitly)
    ///   2. Add new user via UserRepository
    ///   3. Update related entity via AnotherRepository
    ///   4. SaveChangesAsync commits all changes atomically
    /// 
    /// INTERVIEW NOTES - DbContext is UoW:
    /// - EF Core's DbContext already implements UoW pattern
    /// - This interface wraps DbContext for abstraction
    /// - Allows us to mock for testing
    /// - Provides access to all repositories
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// Gets the User repository
        /// 
        /// INTERVIEW NOTES:
        /// - Lazy initialization pattern can be used
        /// - All repositories share the same DbContext instance
        /// - This ensures transaction consistency
        /// </summary>
        IUserRepository Users { get; }

        // Additional repositories would be added here:
        // IProductRepository Products { get; }
        // IOrderRepository Orders { get; }
        // etc.

        /// <summary>
        /// Saves all changes made in this unit of work to the database
        /// 
        /// INTERVIEW NOTES - SaveChangesAsync:
        /// - Calls EF Core's SaveChangesAsync internally
        /// - Wraps all changes in a transaction
        /// - If any operation fails, all changes are rolled back
        /// - Returns number of affected rows
        /// - CancellationToken allows cancellation (e.g., request timeout)
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        /// <returns>Number of state entries written to the database</returns>
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Begins a new database transaction
        /// 
        /// INTERVIEW NOTES - Explicit Transactions:
        /// - EF Core auto-wraps SaveChanges in a transaction
        /// - Use BeginTransaction for multi-SaveChanges scenarios
        /// - Example: Import 1000 users in batches
        /// - Can commit or rollback manually
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Commits the current transaction
        /// 
        /// INTERVIEW NOTES:
        /// - Only call if BeginTransactionAsync was called
        /// - Makes all changes permanent
        /// - Releases database locks
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Rolls back the current transaction
        /// 
        /// INTERVIEW NOTES:
        /// - Reverts all changes since BeginTransactionAsync
        /// - Used in catch blocks for error handling
        /// - Ensures database consistency
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);

        // IDisposable.Dispose will be implemented to dispose DbContext
        // This ensures proper cleanup of database connections
    }
}
