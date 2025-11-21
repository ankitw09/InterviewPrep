using InterviewAPI.Core.Interfaces;
using InterviewAPI.DataAccess.Data;
using InterviewAPI.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace InterviewAPI.DataAccess.UnitOfWork
{
    /// <summary>
    /// Unit of Work Implementation
    /// 
    /// INTERVIEW NOTES - Unit of Work Pattern:
    /// - Maintains a list of objects affected by a business transaction
    /// - Coordinates the writing out of changes
    /// - Ensures all changes succeed or fail together (ACID)
    /// - One SaveChanges call for multiple repository operations
    /// 
    /// INTERVIEW NOTES - Transaction Example:
    /// Imagine transferring money between accounts:
    /// 1. Deduct $100 from Account A
    /// 2. Add $100 to Account B
    /// Both must succeed or both must fail (atomicity)
    /// Unit of Work ensures this with a single SaveChanges
    /// 
    /// INTERVIEW NOTES - UoW vs Repository:
    /// - Repository: Manages queries for one entity type
    /// - Unit of Work: Manages transactions across multiple repositories
    /// - UoW owns the DbContext
    /// - Repositories share that DbContext instance
    /// - This ensures all changes are tracked in one context
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        /// <summary>
        /// The database context (shared by all repositories)
        /// 
        /// INTERVIEW NOTES - Single DbContext:
        /// - All repositories in this UoW share one DbContext
        /// - Ensures transaction consistency
        /// - All changes tracked in one change tracker
        /// - One SaveChanges commits everything
        /// </summary>
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Current database transaction (optional, for explicit transactions)
        /// 
        /// INTERVIEW NOTES - Transactions:
        /// - SaveChanges auto-wraps in a transaction
        /// - Explicit transactions for multi-SaveChanges scenarios
        /// - Null until BeginTransactionAsync is called
        /// </summary>
        private IDbContextTransaction? _transaction;

        /// <summary>
        /// User repository instance (lazy initialization)
        /// 
        /// INTERVIEW NOTES - Lazy Initialization:
        /// - Repository created only when first accessed
        /// - Saves memory if repository not used
        /// - Null-forgiving operator (!) because we initialize on access
        /// </summary>
        private IUserRepository? _userRepository;

        /// <summary>
        /// Constructor accepting DbContext
        /// 
        /// INTERVIEW NOTES - Dependency Injection:
        /// - DbContext injected by DI container
        /// - Scoped lifetime: one instance per HTTP request
        /// - Ensures repository consistency within a request
        /// </summary>
        /// <param name="context">The database context</param>
        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Gets the User repository
        /// 
        /// INTERVIEW NOTES - Lazy Loading Pattern:
        /// - ??= is null-coalescing assignment operator (C# 8.0+)
        /// - If _userRepository is null, create new instance
        /// - If not null, return existing instance
        /// - Ensures repository created only once
        /// - All accesses share same repository instance
        /// </summary>
        public IUserRepository Users => _userRepository ??= new UserRepository(_context);

        // Additional repositories would be added here:
        // public IProductRepository Products => _productRepository ??= new ProductRepository(_context);
        // public IOrderRepository Orders => _orderRepository ??= new OrderRepository(_context);

        /// <summary>
        /// Saves all changes to the database
        /// 
        /// INTERVIEW NOTES - SaveChangesAsync:
        /// - Calls DbContext.SaveChangesAsync
        /// - Detects all tracked changes (Added, Modified, Deleted)
        /// - Generates SQL commands (INSERT, UPDATE, DELETE)
        /// - Wraps in a transaction automatically
        /// - Returns number of affected rows
        /// - If any operation fails, entire transaction rolls back
        /// 
        /// INTERVIEW NOTES - Why async?
        /// - Database I/O is slow (network latency)
        /// - Async releases thread while waiting
        /// - Better scalability in web apps
        /// - Can handle more concurrent requests
        /// 
        /// INTERVIEW NOTES - Return Value:
        /// - Returns number of state entries written
        /// - Can be used to verify changes were saved
        /// - 0 means no changes were tracked
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Number of state entries written to database</returns>
        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Begins an explicit database transaction
        /// 
        /// INTERVIEW NOTES - Explicit Transactions:
        /// - Use when you need multiple SaveChanges calls
        /// - Example: Import 10,000 records in batches of 1000
        ///   - SaveChanges after each batch
        ///   - All batches in one transaction
        /// - Gives you control over transaction scope
        /// - Must call CommitTransactionAsync or RollbackTransactionAsync
        /// 
        /// INTERVIEW NOTES - When to Use:
        /// - Multiple SaveChanges in one operation
        /// - Complex business transactions spanning multiple requests (rare)
        /// - Most cases: SaveChanges auto-transaction is sufficient
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        }

        /// <summary>
        /// Commits the current transaction
        /// 
        /// INTERVIEW NOTES - Commit:
        /// - Makes all changes permanent
        /// - Releases database locks
        /// - Call after all SaveChanges in explicit transaction
        /// - If exception occurs before commit, changes roll back
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync(cancellationToken);
                await _transaction.DisposeAsync(); // Clean up transaction
                _transaction = null;
            }
        }

        /// <summary>
        /// Rolls back the current transaction
        /// 
        /// INTERVIEW NOTES - Rollback:
        /// - Reverts all changes since BeginTransactionAsync
        /// - Called in catch blocks for error handling
        /// - Ensures database consistency
        /// - Example:
        ///   try {
        ///     await BeginTransactionAsync();
        ///     // operations...
        ///     await SaveChangesAsync();
        ///     await CommitTransactionAsync();
        ///   }
        ///   catch {
        ///     await RollbackTransactionAsync();
        ///     throw;
        ///   }
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync(cancellationToken);
                await _transaction.DisposeAsync(); // Clean up transaction
                _transaction = null;
            }
        }

        /// <summary>
        /// Disposes the Unit of Work and DbContext
        /// 
        /// INTERVIEW NOTES - IDisposable Pattern:
        /// - Implements IDisposable for proper resource cleanup
        /// - Calls DbContext.Dispose() to close database connection
        /// - Called automatically by DI container at end of request
        /// - Also disposes any active transaction
        /// - Important for preventing memory leaks and connection pool exhaustion
        /// 
        /// INTERVIEW NOTES - Lifetime in ASP.NET Core:
        /// - UnitOfWork registered as Scoped
        /// - Created at request start
        /// - Disposed at request end
        /// - Don't manually dispose in controllers (DI handles it)
        /// </summary>
        public void Dispose()
        {
            // Dispose transaction if still active
            _transaction?.Dispose();
            
            // Dispose DbContext (closes connection)
            _context?.Dispose();
        }
    }
}
