# .NET Web API Interview Project - Complete Guide

## 📚 Project Overview

This is a comprehensive .NET 9 Web API project demonstrating **industry best practices** and **interview-ready architecture**. Built specifically for interview preparation, every component includes detailed explanations of concepts, design patterns, and architectural decisions.

### 🎯 Project Purpose
- **Interview Preparation**: Heavily commented code explaining WHY and HOW
- **Best Practices**: N-tier architecture, SOLID principles, design patterns
- **Real-World Implementation**: JWT authentication, BCrypt password hashing, structured logging
- **Database First**: EF Core with SQL Server, demonstrating database-first approach

---

## 🏗️ Architecture

### N-Tier Architecture Layers

```
InterviewAPI.API (Presentation Layer)
    ↓
InterviewAPI.Business (Business Logic Layer)
    ↓
InterviewAPI.DataAccess (Data Access Layer)
    ↓
InterviewAPI.Core (Domain/Shared Layer)
    ↓
SQL Server Database
```

---

## 🔑 Key Features & Interview Topics

### 1. **Repository Pattern with Unit of Work**
- **Generic Repository**: `IRepository<TEntity>` for common CRUD operations
- **Specific Repositories**: `IUserRepository` with domain-specific queries
- **Unit of Work**: Transaction management, single `SaveChanges()` call

**Interview Talking Points**:
- Why Repository Pattern? (Abstraction, testability, centralized data logic)
- Why Unit of Work? (Transaction consistency, single commit point)
- Lazy initialization of repositories (performance optimization)

### 2. **Data Transfer Objects (DTOs)**
- `UserRegisterDto`: Input validation for registration
- `UserLoginDto`: Login credentials
- `UserResponseDto`: Safe output (excludes `PasswordHash`)
- `LoginResponseDto`: JWT token response

**Interview Talking Points**:
- Why DTOs? (Security, decoupling, validation)
- Preventing over-posting attacks
- Excluding sensitive data from API responses

### 3. **JWT Authentication (Stateless)**
- Token generation with claims (user ID, email, name)
- Signature verification using HMAC-SHA256
- Token validation (signature, issuer, audience, expiration)
- `[Authorize]` attribute for protected endpoints

**Interview Talking Points**:
- JWT structure: Header.Payload.Signature
- JWT vs Session Cookies (stateless, scalable, no session affinity)
- Claims-based authentication
- Token expiration strategies

### 4. **Password Security**
- BCrypt hashing with work factor 12
- Automatic salt generation
- Constant-time comparison (prevents timing attacks)
- `BCrypt.Verify()` for authentication

**Interview Talking Points**:
- Why BCrypt? (Slow, adaptive,salt included)
- Rainbow table attack prevention
- Work factor adjustment for security vs. performance

### 5. **Dependency Injection**
- Built-in ASP.NET Core DI container
- Service lifetimes: **Singleton**, **Scoped**, **Transient**
- Extension methods for organized registration
- Constructor injection

**Interview Talking Points**:
- Service lifetime differences
- Why DbContext is Scoped (one per request, thread safety)
- Dependency Inversion Principle (SOLID)

### 6. **Middleware Pipeline**
Order matters! Proper middleware sequence:
1. Exception Handling (global error catching)
2. Request Logging (performance tracking)
3. HTTPS Redirection
4. Routing
5. CORS
6. **Authentication** (who you are)
7. **Authorization** (what you can do)
8. Endpoints (controllers)

**Interview Talking Points**:
- Middleware execution flow (request → middleware chain → endpoint → reverse → response)
- Custom middleware implementation (`InvokeAsync` method)
- Short-circuiting the pipeline

### 7. **Entity Framework Core**
- **Database First** approach
- `DbContext` lifecycle and change tracking
- Fluent API vs. Data Annotations
- `AsNoTracking()` for read-only queries
- Async operations for scalability

**Interview Talking Points**:
- DbContext change tracking (Added, Modified, Deleted, Unchanged)
- `SaveChanges()` vs. `SaveChangesAsync()`
- Deferred execution vs. immediate execution
- `FindAsync()` optimization (checks local cache first)

### 8. **AutoMapper**
- Object-to-object mapping
- Convention-based mapping
- Profile configuration
- Entity ↔ DTO conversions

**Interview Talking Points**:
- Why AutoMapper? (Reduces boilerplate, maintainability)
- Convention vs. custom mapping
- Performance considerations

### 9. **Structured Logging (Serilog)**
- Multiple sinks (Console, File)
- Log levels (Information, Warning, Error, etc.)
- Structured data logging
- Performance monitoring (slow request detection)

**Interview Talking Points**:
- Structured vs. text logging
- Log rotation strategies
- Production logging (Application Insights integration)

### 10. **CORS (Cross-Origin Resource Sharing)**
- Security feature enforced by browsers
- Origin = Protocol + Domain + Port
- Allowing frontend apps to call API

**Interview Talking Points**:
- Why CORS? (Prevents malicious cross-origin requests)
- Development vs. production policies
- Preflight requests (OPTIONS)

---

## 📁 Project Structure

```
InterviewAPI/
├── InterviewAPI.API/              # Presentation Layer
│   ├── Controllers/
│   │   └── UsersController.cs     # HTTP endpoints, IActionResult
│   ├── Program.cs                 # Startup, middleware pipeline
│   └── appsettings.json           # Configuration
│
├── InterviewAPI.Business/         # Business Logic Layer
│   ├── Interfaces/
│   │   └── IUserService.cs       # Service contracts
│   ├── Services/
│   │   └── UserService.cs        # Business logic, validation
│   └── Mapping/
│       └── MappingProfile.cs     # AutoMapper configuration
│
├── InterviewAPI.DataAccess/       # Data Access Layer
│   ├── Data/
│   │   └── ApplicationDbContext.cs  # EF Core DbContext
│   ├── Repositories/
│   │   ├── Repository.cs         # Generic repository
│   │   └── UserRepository.cs     # User-specific queries
│   └── UnitOfWork/
│       └── UnitOfWork.cs         # Transaction management
│
├── InterviewAPI.Core/             # Domain/Shared Layer
│   ├── Models/
│   │   └── User.cs               # Entity model
│   ├── DTOs/                     # Data Transfer Objects
│   │   ├── UserRegisterDto.cs
│   │   ├── UserLoginDto.cs
│   │   ├── UserResponseDto.cs
│   │   └── LoginResponseDto.cs
│   └── Interfaces/               # Repository interfaces
│       ├── IRepository.cs
│       ├── IUserRepository.cs
│       └── IUnitOfWork.cs
│
└── InterviewAPI.Infrastructure/   # Cross-Cutting Concerns
    ├── Security/
    │   └── JwtTokenGenerator.cs  # JWT creation
    ├── Settings/
    │   └── JwtSettings.cs        # Configuration models
    ├── Middleware/
    │   ├── ExceptionHandlingMiddleware.cs
    │   └── RequestLoggingMiddleware.cs
    └── Extensions/
        └── ServiceExtensions.cs  # DI setup
```

---

## 🚀 Getting Started

### Prerequisites
- **.NET 9 SDK** (or .NET 6/7/8)
- **SQL Server** (LocalDB, Express, or Full)
- **Visual Studio 2022** or **VS Code**
- **SQL Server Management Studio** (SSMS) or **Azure Data Studio** (optional)

### 1. Database Setup

Run the SQL script in `Database/Setup.sql`:
```sql
-- Creates InterviewDB database
-- Creates Users table with unique index on Email
-- Inserts sample data
```

**Connection String**: Update `appsettings.json` if needed:
```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=InterviewDB;Trusted_Connection=true;TrustServerCertificate=true;"
```

### 2. Build the Project

```bash
cd InterviewAPI/InterviewAPI.API
dotnet build
```

### 3. Run the Application

```bash
dotnet run
```

The API will start on:
- HTTPS: `https://localhost:7xxx`
- HTTP: `http://localhost:5xxx`

### 4. Access Swagger UI

Navigate to: `https://localhost:7xxx/swagger`

Interactive API documentation for testing endpoints.

---

## 🧪 Testing the API

### 1. Register a New User

**POST** `/api/users/register`

```json
{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@example.com",
  "password": "SecurePass123",
  "country": "USA",
  "mobileNumber": "+1234567890",
  "profession": "Software Engineer"
}
```

**Response** (201 Created):
```json
{
  "id": 1,
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@example.com",
  "country": "USA",
  "mobileNumber": "+1234567890",
  "profession": "Software Engineer",
  "createdDate": "2024-01-15T10:30:00Z"
}
```

### 2. Login

**POST** `/api/users/login`

```json
{
  "email": "john.doe@example.com",
  "password": "SecurePass123"
}
```

**Response** (200 OK):
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": 1,
    "firstName": "John",
    "lastName": "Doe",
    "email": "john.doe@example.com",
    ...
  }
}
```

**Copy the token** for authenticated requests!

### 3. Get All Users

**GET** `/api/users`

No authentication required.

### 4. Get User by ID (Protected)

**GET** `/api/users/1`

**Headers**:
```
Authorization: Bearer {your-token-here}
```

---

## 🎓 Interview Questions & Answers

### **Q1: Explain N-Tier Architecture**

**Answer**: N-tier architecture separates application into layers:
- **Presentation** (API): Handles HTTP requests
- **Business Logic** (Services): Business rules, validation
- **Data Access** (Repositories): Database queries
- **Domain** (Models, DTOs): Shared contracts

**Benefits**:
- Separation of Concerns
- Testability (mock layers)
- Maintainability
- Scalability (layers can be distributed)

---

### **Q2: What is Repository Pattern?**

**Answer**: Abstracts data access logic from business logic. Provides collection-like interface for entities.

**Benefits**:
- Testability (mock repositories)
- Centralized data logic
- Can swap data sources (EF → Dapper)
- Single Responsibility Principle

**Implementation**: `IRepository<TEntity>` with CRUD operations, specific repositories like `IUserRepository` for domain queries.

---

### **Q3: What is Unit of Work?**

**Answer**: Manages transactions across multiple repository operations. Ensures all changes committed together or rolled back.

**Benefits**:
- Transaction consistency (ACID)
- Single `SaveChanges()` call
- Coordinates multiple repositories

**Implementation**: UnitOfWork holds DbContext, exposes repositories, provides `SaveChangesAsync()`.

---

### **Q4: Why DTOs?**

**Answer**: Data Transfer Objects for API contracts.

**Benefits**:
1. **Security**: Exclude sensitive fields (PasswordHash)
2. **Decoupling**: API contract independent of database schema
3. **Validation**: Input validation attributes
4. **Flexibility**: Combine data from multiple entities

**Example**: `UserResponseDto` excludes `PasswordHash`, `UserRegisterDto` has validation.

---

### **Q5: JWT vs Session Cookies?**

**Answer**:

**JWT**:
- Stateless (no server storage)
- Scalable (no session affinity)
- Self-contained (claims in token)
- Can't invalidate before expiration

**Session Cookies**:
- Stateful (server stores session)
- Easy to invalidate
- Requires session store or affinity
- Smaller payload

Use **JWT** for stateless APIs, microservices. Use **sessions** for monolithic apps with server-side session management.

---

### **Q6: Explain Middleware Pipeline**

**Answer**: Chain of components processing HTTP requests.

**Flow**: Request → M1 → M2 → M3 → Endpoint → M3 → M2 → M1 → Response

**Order matters**:
1. Exception handling (catch all errors)
2. Logging
3. HTTPS redirection
4. Routing
5. CORS
6. Authentication (identify user)
7. Authorization (check permissions)
8. Endpoints

---

### **Q7: Service Lifetimes?**

**Answer**:

**Transient**: New instance every request. Use for stateless, lightweight services.

**Scoped**: One instance per HTTP request. Use for DbContext, UnitOfWork.

**Singleton**: Single instance for application lifetime. Use for configuration, logging.

**DbContext is Scoped** because:
- One per request ensures consistency
- All repositories share same context
- Disposed after request (connection released)
- Not thread-safe

---

### **Q8: [Authorize] vs [AllowAnonymous]?**

**Answer**:

**[Authorize]**: Requires authentication. Returns 401 if no valid token.
- Can specify roles: `[Authorize(Roles = "Admin")]`
- Can specify policies: `[Authorize(Policy = "MinimumAge")]`

**[AllowAnonymous]**: Bypasses authentication, even if controller has `[Authorize]`.

---

### **Q9: IActionResult vs ActionResult<T>?**

**Answer**:

**IActionResult**: Returns any type (Ok, NotFound, BadRequest, etc.). Not strongly typed.

**ActionResult<T>**: Strongly-typed result. Returns either `T` or `IActionResult`.

```csharp
// ActionResult<T>
public async Task<ActionResult<UserResponseDto>> GetUser(int id)
{
    var user = await _service.GetUserAsync(id);
    if (user == null) return NotFound(); // IActionResult
    return user; // Implicit conversion to Ok(user)
}
```

**Benefits**: IntelliSense, compile-time checking.

---

### **Q10: Explain BCrypt Password Hashing**

**Answer**: Industry-standard password hashing algorithm.

**Features**:
- **Slow by design** (prevents brute force)
- **Work factor** (adjustable iterations)
- **Automatic salt** (unique per password)
- **One-way** (can't reverse to plain text)

**Usage**:
```csharp
string hash = BCrypt.HashPassword(plaintext, workFactor: 12);
bool isValid = BCrypt.Verify(plaintext, hash);
```

**Why not MD5/SHA**? These are fast, designed for data integrity, not password security.

---

## 📝 Code Comments Philosophy

Every file includes **interview-focused comments** explaining:
- **WHAT**: What the code does
- **WHY**: Why this approach was chosen
- **HOW**: How it works internally
- **ALTERNATIVES**: Other approaches and trade-offs

**Example**:
```csharp
/// INTERVIEW NOTES - Repository Pattern:
/// - Abstracts data access logic from business logic
/// - Provides a collection-like interface for working with entities
/// - Benefits:
///   1. Separation of Concerns: Business logic doesn't know about EF Core
///   2. Testability: Easy to mock for unit tests
///   3. Centralized Data Logic: All queries in one place
```

---

## 🛠️ Technology Stack

| Layer | Technology |
|-------|-----------|
| Framework | .NET 9 Web API |
| ORM | Entity Framework Core 9 |
| Database | SQL Server (LocalDB/Express/Full) |
| Authentication | JWT Bearer (Microsoft.AspNetCore.Authentication.JwtBearer) |
| Password Hashing | BCrypt.Net-Next |
| Object Mapping | AutoMapper |
| Logging | Serilog (Console + File sinks) |
| Monitoring | Application Insights (optional) |
| API Documentation | Swagger/OpenAPI (Swashbuckle) |

---

## 🎯 Interview Preparation Checklist

- ✅ Explain N-tier architecture and layer responsibilities
- ✅ Describe Repository Pattern and Unit of Work
- ✅ Explain DTOs and their purpose
- ✅ Discuss JWT authentication flow
- ✅ Explain BCrypt password hashing
- ✅ Describe middleware pipeline and order
- ✅ Explain service lifetimes (Transient/Scoped/Singleton)
- ✅ Discuss IActionResult and HTTP status codes
- ✅ Explain CORS and security implications
- ✅ Describe async/await and scalability benefits
- ✅ Discuss Entity Framework change tracking
- ✅ Explain `[Authorize]` attribute and claims-based auth
- ✅ Describe AutoMapper conventions

---

## 📚 Additional Resources

- [ASP.NET Core Documentation](https://learn.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [JWT.io](https://jwt.io/) - Decode and verify JWT tokens
- [OWASP Top 10](https://owasp.org/www-project-top-ten/) - Security best practices

---

## 🤝 Contributing

This is an interview preparation project. Feel free to:
- Add more endpoints (Update, Delete)
- Implement refresh tokens
- Add role-based authorization
- Implement pagination
- Add unit tests

---

## 📄 License

This project is for educational and interview preparation purposes.

---

## ✨ Final Notes

This project demonstrates:
- Clean, maintainable code architecture
- Industry best practices
- Security-first approach
- Scalability considerations
- Interview-ready explanations

**Good luck with your interviews! 🚀**
