/*
 * Database Setup Script for InterviewAPI
 * 
 * This script creates the InterviewDB database and Users table
 * Run this in SQL Server Management Studio (SSMS) or Azure Data Studio
 * 
 * INTERVIEW NOTES - Database First Approach:
 * - Create database and tables manually (SQL scripts)
 * - Then generate EF Core models from existing database
 * - Alternative: Code First (create models first, generate database)
 * - This project uses Database First as requested
 */

-- ========================================
-- Step 1: Create Database
-- ========================================

-- Check if database exists, drop if it does (for clean setup)
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'InterviewDB')
BEGIN
    ALTER DATABASE InterviewDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE InterviewDB;
END
GO

-- Create new database
CREATE DATABASE InterviewDB;
GO

-- Use the database
USE InterviewDB;
GO

-- ========================================
-- Step 2: Create Users Table
-- ========================================

/*
 * INTERVIEW NOTES - Table Design:
 * - Id: Primary key, auto-increment (IDENTITY)
 * - Email: Unique constraint (no two users with same email)
 * - PasswordHash: Stores hashed password (never plain text)
 * - CreatedDate: Automatically set to current UTC time
 * - All string fields use NVARCHAR (Unicode support)
 * - Indexes on Email for fast lookups
 */

CREATE TABLE Users
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(255) NOT NULL,
    PasswordHash NVARCHAR(500) NOT NULL,
    Country NVARCHAR(100) NOT NULL,
    MobileNumber NVARCHAR(20) NOT NULL,
    Profession NVARCHAR(100) NOT NULL,
    CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);
GO

-- ========================================
-- Step 3: Create Unique Index on Email
-- ========================================

/*
 * INTERVIEW NOTES - Unique Index:
 * - Ensures no duplicate emails
 * - Enforced at database level (data integrity)
 * - Also improves query performance (fast email lookups)
 * - Used by UserExistsAsync and GetByEmailAsync queries
 */

CREATE UNIQUE INDEX IX_Users_Email ON Users(Email);
GO

-- ========================================
-- Step 4: Insert Sample Data (Optional)
-- ========================================

/*
 * Sample users for testing
 * Passwords are hashed using BCrypt
 * Plain text passwords (for testing):
 * - john.doe@example.com: Password123
 * - jane.smith@example.com: SecurePass456
 */

INSERT INTO Users (FirstName, LastName, Email, PasswordHash, Country, MobileNumber, Profession)
VALUES 
('John', 'Doe', 'john.doe@example.com', '$2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TtxMQJqhN8/LewY5GyYIBq.1b8m6', 'USA', '+1234567890', 'Software Engineer'),
('Jane', 'Smith', 'jane.smith@example.com', '$2a$12$8K1p3YGoZdMd5ohYMZz5YOWQm2z3cxHULqXqN.yYh/uCjOX1QYSZe', 'Canada', '+9876543210', 'Data Scientist');
GO

-- ========================================
-- Step 5: Verify Setup
-- ========================================

-- Check if table was created
SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Users';

-- Check table structure
EXEC sp_help 'Users';

-- View sample data
SELECT Id, FirstName, LastName, Email, Country, MobileNumber, Profession, CreatedDate FROM Users;
GO

/*
 * INTERVIEW NOTES - Next Steps:
 * 
 * After running this script:
 * 1. Database and table are created
 * 2. Update connection string in appsettings.json if needed
 * 3. Verify EF Core can connect (ApplicationDbContext)
 * 4. Run the application and test endpoints
 * 
 * INTERVIEW NOTES - Database First Model Generation (Optional):
 * If you want to generate

 models from the database:
 * 
 * Run this in Package Manager Console:
 * Scaffold-DbContext "Server=(localdb)\mssqllocaldb;Database=InterviewDB;Trusted_Connection=true;TrustServerCertificate=true;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -DataAnnotations -Force
 * 
 * However, for this project, we've already created the User model manually
 * This gives us more control and allows for better comments/documentation
 */
