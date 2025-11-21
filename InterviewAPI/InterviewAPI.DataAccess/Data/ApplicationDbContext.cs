using InterviewAPI.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace InterviewAPI.DataAccess.Data
{
    /// <summary>
    /// Application Database Context - the bridge between your code and the database
    /// 
    /// INTERVIEW NOTES - What is DbContext?
    /// - DbContext is the primary class for interacting with the database in EF Core
    /// - Represents a session with the database
    /// - Allows querying and saving data
    /// - Manages database connections, change tracking, and transactions
    /// - Implements Unit of Work and Repository patterns internally
    /// 
    /// INTERVIEW NOTES - DbContext Lifetime:
    /// - Typically scoped per request in web applications
    /// - Created at request start, disposed at request end
    /// - Don't share DbContext across threads
    /// - Don't keep DbContext alive too long (memory leaks)
    /// 
    /// INTERVIEW NOTES - Change Tracking:
    /// - DbContext tracks all entities it loads from database
    /// - Knows what changed (Added, Modified, Deleted, Unchanged)
    /// - SaveChanges() generates SQL based on tracked changes
    /// - AsNoTracking() for read-only queries (better performance)
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        /// <summary>
        /// Constructor accepting DbContextOptions
        /// 
        /// INTERVIEW NOTES - Constructor Injection:
        /// - DbContextOptions configured in Startup/Program.cs
        /// - Contains connection string and provider (SQL Server)
        /// - Allows testing with different configurations
        /// - ASP.NET Core DI container creates and injects this
        /// </summary>
        /// <param name="options">Configuration options for this context</param>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
            // Base class (DbContext) handles initialization
        }

        /// <summary>
        /// DbSet representing the Users table
        /// 
        /// INTERVIEW NOTES - DbSet<T>:
        /// - Represents a collection of entities in the database
        /// - Each DbSet maps to a database table
        /// - Provides LINQ query interface (IQueryable<T>)
        /// - Add(), Remove(), Update() methods for modifications
        /// - Example query: Users.Where(u => u.Email == "test@test.com")
        /// </summary>
        public DbSet<User> Users { get; set; } = null!;

        // Additional DbSets would be added here:
        // public DbSet<Product> Products { get; set; }
        // public DbSet<Order> Orders { get; set; }

        /// <summary>
        /// Configures the model using Fluent API
        /// 
        /// INTERVIEW NOTES - OnModelCreating:
        /// - Alternative to Data Annotations for configuration
        /// - Fluent API has more features than attributes
        /// - Executed once when model is first accessed
        /// - Configures: relationships, indexes, constraints, data types, etc.
        /// 
        /// INTERVIEW NOTES - Fluent API vs Data Annotations:
        /// - Data Annotations: Simple, in the entity class, limited features
        /// - Fluent API: Powerful, separates concerns, all features available
        /// - Can use both together (Fluent API takes precedence)
        /// - Best practice: Use both - annotations for basics, Fluent API for complex
        /// </summary>
        /// <param name="modelBuilder">Used to construct the model for this context</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure User entity
            modelBuilder.Entity<User>(entity =>
            {
                // Table name (already specified by [Table] attribute, but showing Fluent API)
                // entity.ToTable("Users");

                // Primary Key configuration
                entity.HasKey(e => e.Id);

                // Configure Email property
                entity.Property(e => e.Email)
                    .IsRequired() // NOT NULL
                    .HasMaxLength(200); // VARCHAR(200)

                // Create unique index on Email for fast lookups and uniqueness
                // INTERVIEW NOTES - Indexes:
                // - Speed up queries on indexed columns
                // - Unique index prevents duplicate emails
                // - Trade-off: Faster reads, slower writes (index maintenance)
                // - Essential for login queries (SELECT * FROM Users WHERE Email = @email)
                entity.HasIndex(e => e.Email)
                    .IsUnique() // Ensures no duplicate emails
                    .HasDatabaseName("IX_Users_Email"); // Custom index name

                // Configure FirstName
                entity.Property(e => e.FirstName)
                    .IsRequired()
                    .HasMaxLength(100);

                // Configure LastName
                entity.Property(e => e.LastName)
                    .IsRequired()
                    .HasMaxLength(100);

                // Configure Country
                entity.Property(e => e.Country)
                    .IsRequired()
                    .HasMaxLength(100);

                // Configure MobileNo
                entity.Property(e => e.MobileNo)
                    .IsRequired()
                    .HasMaxLength(20);

                // Configure Profession
                entity.Property(e => e.Profession)
                    .IsRequired()
                    .HasMaxLength(100);

                // Configure PasswordHash
                entity.Property(e => e.PasswordHash)
                    .IsRequired()
                    .HasMaxLength(500); // BCrypt hashes are ~60 chars, allowing extra space

                // Configure CreatedDate with default value
                // INTERVIEW NOTES - Default Values:
                // - HasDefaultValueSql sets database-level default
                // - GETUTCDATE() is SQL Server function for current UTC time
                // - Ensures CreatedDate is set even if forgotten in code
                entity.Property(e => e.CreatedDate)
                    .IsRequired()
                    .HasDefaultValueSql("GETUTCDATE()"); // SQL Server function
            });

            // Additional entity configurations would go here
            // modelBuilder.Entity<Product>(entity => { ... });
        }

        /// <summary>
        /// Override SaveChanges to add custom logic (optional)
        /// 
        /// INTERVIEW NOTES - SaveChanges Override:
        /// - Can intercept before saving to add custom logic
        /// - Common uses: Auto-set CreatedDate, UpdatedDate, CreatedBy
        /// - Add audit logging
        /// - Soft delete implementation (set IsDeleted instead of deleting)
        /// - This example is for demonstration; actual implementation would be in async version
        /// </summary>
        public override int SaveChanges()
        {
            // Example: Auto-set timestamps (if needed)
            // var entries = ChangeTracker.Entries()
            //     .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);
            
            // foreach (var entry in entries)
            // {
            //     if (entry.Entity is BaseEntity baseEntity)
            //     {
            //         if (entry.State == EntityState.Added)
            //             baseEntity.CreatedDate = DateTime.UtcNow;
            //         
            //         baseEntity.UpdatedDate = DateTime.UtcNow;
            //     }
            // }

            return base.SaveChanges();
        }

        /// <summary>
        /// Async version of SaveChanges (recommended for web apps)
        /// 
        /// INTERVIEW NOTES - Why SaveChangesAsync?
        /// - Database I/O is slow (network latency, disk access)
        /// - Async releases thread while waiting
        /// - Better scalability in web applications
        /// - Always prefer async in ASP.NET Core
        /// </summary>
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Custom logic here if needed (auto-timestamps, audit, etc.)
            
            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
