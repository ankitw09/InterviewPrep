using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace InterviewAPI.Core.Interfaces
{
    /// <summary>
    /// Generic Repository Interface following Repository Pattern
    /// 
    /// INTERVIEW NOTES - Repository Pattern:
    /// - Abstracts data access logic from business logic
    /// - Provides a collection-like interface for working with entities
    /// - Benefits:
    ///   1. Separation of Concerns: Business logic doesn't know about EF Core
    ///   2. Testability: Easy to mock for unit tests
    ///   3. Centralized Data Logic: All queries in one place
    ///   4. Multiple Data Source Support: Can swap EF for Dapper, ADO.NET, etc.
    /// 
    /// INTERVIEW NOTES - Generic Repository:
    /// - TEntity is a type parameter (works with any entity class)
    /// - Avoids code duplication (don't need UserRepository, ProductRepository, etc.)
    /// - Provides common CRUD operations for all entities
    /// - Can be extended with specific repository interfaces (e.g., IUserRepository)
    /// 
    /// INTERVIEW NOTES - Why Async?
    /// - Database calls are I/O-bound operations (waiting for network/disk)
    /// - Async frees up thread pool threads while waiting
    /// - Better scalability: handles more concurrent requests
    /// - All modern apps should use async for I/O operations
    /// - Naming convention: Async suffix (e.g., GetAllAsync)
    /// </summary>
    /// <typeparam name="TEntity">The entity type this repository works with</typeparam>
    public interface IRepository<TEntity> where TEntity : class
    {
        /// <summary>
        /// Gets all entities from the database
        /// 
        /// INTERVIEW NOTES:
        /// - Returns all records (use with caution on large tables!)
        /// - Consider pagination for production (skip/take or cursor-based)
        /// - CancellationToken allows request cancellation (if user navigates away)
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        /// <returns>List of all entities</returns>
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets an entity by its primary key (ID)
        /// 
        /// INTERVIEW NOTES:
        /// - Returns null if not found (use nullable reference type)
        /// - ID parameter is generic (could be int, Guid, string, etc.)
        /// </summary>
        /// <param name="id">Primary key value</param>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        /// <returns>Entity if found, null otherwise</returns>
        Task<TEntity?> GetByIdAsync(object id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Finds entities matching a condition (predicate)
        /// 
        /// INTERVIEW NOTES - Expression Trees:
        /// - Expression<Func<TEntity, bool>> is a lambda expression tree
        /// - Allows dynamic query building (LINQ to SQL)
        /// - EF Core translates this to SQL WHERE clause
        /// - Example: Find(u => u.Email == "test@example.com")
        /// </summary>
        /// <param name="predicate">Condition to filter entities</param>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        /// <returns>Entities matching the condition</returns>
        Task<IEnumerable<TEntity>> FindAsync(
            Expression<Func<TEntity, bool>> predicate, 
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the first entity matching a condition, or null if not found
        /// 
        /// INTERVIEW NOTES:
        /// - Similar to FindAsync but returns single entity
        /// - More efficient than FindAsync when you only need one
        /// - Translates to SQL: SELECT TOP 1 ... WHERE ...
        /// </summary>
        /// <param name="predicate">Condition to filter</param>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        /// <returns>First matching entity or null</returns>
        Task<TEntity?> FirstOrDefaultAsync(
            Expression<Func<TEntity, bool>> predicate, 
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Adds a new entity to the database
        /// 
        /// INTERVIEW NOTES:
        /// - EF Core tracks this as "Added" state
        /// - Changes are NOT saved until SaveChangesAsync is called
        /// - Part of Unit of Work pattern
        /// </summary>
        /// <param name="entity">Entity to add</param>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        /// <returns>The added entity (with generated ID if applicable)</returns>
        Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates an existing entity
        /// 
        /// INTERVIEW NOTES:
        /// - EF Core tracks this as "Modified" state
        /// - All properties will be updated (for partial updates, use specific methods)
        /// - Changes are NOT saved until SaveChangesAsync is called
        /// </summary>
        /// <param name="entity">Entity to update</param>
        void Update(TEntity entity);

        /// <summary>
        /// Deletes an entity from the database
        /// 
        /// INTERVIEW NOTES:
        /// - EF Core tracks this as "Deleted" state
        /// - Changes are NOT saved until SaveChangesAsync is called
        /// - Consider soft delete for production (IsDeleted flag)
        /// </summary>
        /// <param name="entity">Entity to delete</param>
        void Delete(TEntity entity);

        /// <summary>
        /// Checks if any entity matches the condition
        /// 
        /// INTERVIEW NOTES:
        /// - More efficient than Count > 0
        /// - Translates to SQL: SELECT CASE WHEN EXISTS (SELECT ...) ...
        /// - Returns immediately after finding first match
        /// </summary>
        /// <param name="predicate">Condition to check</param>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        /// <returns>True if at least one entity matches</returns>
        Task<bool> AnyAsync(
            Expression<Func<TEntity, bool>> predicate, 
            CancellationToken cancellationToken = default);
    }
}
