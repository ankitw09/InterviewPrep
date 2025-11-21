using InterviewAPI.Core.Interfaces;
using InterviewAPI.DataAccess.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace InterviewAPI.DataAccess.Repositories
{
    /// <summary>
    /// Generic Repository Implementation
    /// 
    /// INTERVIEW NOTES - Why implement generic repository?
    /// - Eliminates code duplication for common CRUD operations
    /// - Single implementation for all entity types
    /// - Easier to maintain and test
    /// - Consistent data access patterns across the application
    /// 
    /// INTERVIEW NOTES - DbContext Dependency:
    /// - Repository depends on DbContext (injected via constructor)
    /// - DbContext provides DbSet<TEntity> for each entity type
    /// - Repository wraps DbContext to provide abstraction
    /// - Business layer doesn't need to know about EF Core
    /// </summary>
    /// <typeparam name="TEntity">The entity type this repository manages</typeparam>
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        /// <summary>
        /// The database context
        /// 
        /// INTERVIEW NOTES - Protected vs Private:
        /// - Protected allows derived classes (UserRepository) to access
        /// - Private would hide it from derived classes
        /// - Readonly ensures it's only set in constructor
        /// </summary>
        protected readonly ApplicationDbContext _context;

        /// <summary>
        /// The DbSet for the entity type
        /// 
        /// INTERVIEW NOTES - DbSet:
        /// - Represents the collection of entities in memory and database
        /// - Provides LINQ query capabilities
        /// - Add/Remove/Update methods
        /// - Changes tracked by DbContext
        /// </summary>
        protected readonly DbSet<TEntity> _dbSet;

        /// <summary>
        /// Constructor
        /// 
        /// INTERVIEW NOTES - Constructor Injection:
        /// - DbContext injected by DI container
        /// - Ensures repository always has valid context
        /// - Makes testing easier (can inject mock context)
        /// </summary>
        /// <param name="context">The database context</param>
        public Repository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _dbSet = _context.Set<TEntity>(); // Get DbSet for this entity type
        }

        /// <summary>
        /// Gets all entities from the database
        /// 
        /// INTERVIEW NOTES - ToListAsync:
        /// - Executes the query and returns results
        /// - Async prevents blocking the thread
        /// - Materializes the query (loads data into memory)
        /// - SQL: SELECT * FROM [Table]
        /// </summary>
        public virtual async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet.ToListAsync(cancellationToken);
            
            // For large tables, consider pagination:
            // return await _dbSet.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        }

        /// <summary>
        /// Gets an entity by its ID
        /// 
        /// INTERVIEW NOTES - FindAsync:
        /// - Optimized method for primary key lookups
        /// - Checks local cache first (tracked entities)
        /// - If not found locally, queries database
        /// - More efficient than Where(e => e.Id == id).FirstOrDefaultAsync()
        /// </summary>
        public virtual async Task<TEntity?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FindAsync(new object[] { id }, cancellationToken);
        }

        /// <summary>
        /// Finds entities matching a predicate
        /// 
        /// INTERVIEW NOTES - Expression<Func<TEntity, bool>>:
        /// - Lambda expression tree (not a compiled delegate)
        /// - EF Core translates this to SQL WHERE clause
        /// - Example: Find(u => u.Age > 18) → SELECT * FROM Users WHERE Age > 18
        /// - Where() doesn't execute query (deferred execution)
        /// - ToListAsync() executes the query
        /// </summary>
        public virtual async Task<IEnumerable<TEntity>> FindAsync(
            Expression<Func<TEntity, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet.Where(predicate).ToListAsync(cancellationToken);
        }

        /// <summary>
        /// Gets the first entity matching a predicate or null
        /// 
        /// INTERVIEW NOTES - FirstOrDefaultAsync vs SingleOrDefaultAsync:
        /// - FirstOrDefault: Returns first match, doesn't check for multiple
        /// - SingleOrDefault: Throws if more than one match (stricter)
        /// - First is faster (can stop after finding one)
        /// - Use Single when you expect exactly one result
        /// </summary>
        public virtual async Task<TEntity?> FirstOrDefaultAsync(
            Expression<Func<TEntity, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(predicate, cancellationToken);
        }

        /// <summary>
        /// Adds a new entity
        /// 
        /// INTERVIEW NOTES - AddAsync:
        /// - Marks entity as "Added" in change tracker
        /// - Doesn't execute INSERT immediately
        /// - INSERT happens when SaveChanges is called
        /// - Returns entity with generated ID (after SaveChanges)
        /// 
        /// INTERVIEW NOTES - Why async for Add?:
        /// - AddAsync is actually rarely needed (Add is sufficient)
        /// - Only async because some providers generate keys asynchronously
        /// - For consistency, we use async throughout
        /// </summary>
        public virtual async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddAsync(entity, cancellationToken);
            return entity;
        }

        /// <summary>
        /// Updates an existing entity
        /// 
        /// INTERVIEW NOTES - Update Method:
        /// - Marks entity as "Modified" in change tracker
        /// - All properties will be updated (even unchanged ones)
        /// - Synchronous because it only marks, doesn't hit database
        /// - UPDATE happens when SaveChanges is called
        /// - SQL: UPDATE [Table] SET Col1=@val1, Col2=@val2 WHERE Id=@id
        /// 
        /// INTERVIEW NOTES - Attach vs Update:
        /// - Attach: Marks as "Unchanged" (useful for partial updates)
        /// - Update: Marks as "Modified" (updates all fields)
        /// - Entry(entity).Property(e => e.Name).IsModified for partial update
        /// </summary>
        public virtual void Update(TEntity entity)
        {
            _dbSet.Update(entity);
            
            // Alternative approach for partial updates:
            // _context.Entry(entity).State = EntityState.Modified;
        }

        /// <summary>
        /// Deletes an entity
        /// 
        /// INTERVIEW NOTES - Delete (Remove):
        /// - Marks entity as "Deleted" in change tracker
        /// - DELETE happens when SaveChanges is called
        /// - Synchronous (only marks, doesn't hit database)
        /// - SQL: DELETE FROM [Table] WHERE Id=@id
        /// 
        /// INTERVIEW NOTES - Hard Delete vs Soft Delete:
        /// - Hard Delete: Permanently removes from database (this implementation)
        /// - Soft Delete: Sets IsDeleted flag, keeps data (better for auditing)
        /// - Production apps often use soft delete
        /// - Soft delete: entity.IsDeleted = true; Update(entity);
        /// </summary>
        public virtual void Delete(TEntity entity)
        {
            _dbSet.Remove(entity);
        }

        /// <summary>
        /// Checks if any entity matches the predicate
        /// 
        /// INTERVIEW NOTES - AnyAsync:
        /// - More efficient than Count() > 0
        /// - Stops at first match (doesn't scan entire table)
        /// - SQL: SELECT CASE WHEN EXISTS (SELECT 1 FROM [Table] WHERE ...) THEN 1 ELSE 0 END
        /// - Returns boolean directly
        /// </summary>
        public virtual async Task<bool> AnyAsync(
            Expression<Func<TEntity, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(predicate, cancellationToken);
        }

        // Additional useful methods that could be added:
        
        // Count entities matching predicate
        // public virtual async Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate)
        // {
        //     return await _dbSet.CountAsync(predicate);
        // }

        // Add multiple entities at once
        // public virtual async Task AddRangeAsync(IEnumerable<TEntity> entities)
        // {
        //     await _dbSet.AddRangeAsync(entities);
        // }

        // Delete multiple entities
        // public virtual void DeleteRange(IEnumerable<TEntity> entities)
        // {
        //     _dbSet.RemoveRange(entities);
        // }
    }
}
