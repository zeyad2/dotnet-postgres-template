# Company API - .NET Core Web API Template

A production-ready .NET 9 Web API template following industry best practices with PostgreSQL, Entity Framework Core, Repository Pattern, and AutoMapper.

## Table of Contents
- [Architecture Overview](#architecture-overview)
- [Project Structure](#project-structure)
- [Technologies Used](#technologies-used)
- [Getting Started](#getting-started)
- [Database Setup](#database-setup)
- [Running the Application](#running-the-application)
- [API Endpoints](#api-endpoints)
- [Adding New Entities](#adding-new-entities)
- [Development Guidelines](#development-guidelines)

## Architecture Overview

This template follows a **layered architecture** pattern:

```
Controllers → Services → Repositories → Database
     ↓           ↓
   DTOs    AutoMapper
```

### Key Patterns:
- **Repository Pattern**: Abstracts data access logic
- **Service Layer**: Contains business logic
- **DTO Pattern**: Separates internal models from API contracts
- **Dependency Injection**: Loose coupling and testability

## Project Structure

```
CompanyApi/
├── Controllers/           # API endpoints (HTTP layer)
│   ├── CompaniesController.cs
│   ├── DepartmentsController.cs
│   └── EmployeesController.cs
├── Data/                  # Database context and repositories
│   ├── ApplicationDbContext.cs
│   └── Repositories/
│       ├── IRepository.cs
│       ├── Repository.cs
│       ├── ICompanyRepository.cs
│       ├── CompanyRepository.cs
│       └── ... (other repositories)
├── Models/
│   ├── Entities/         # Database entities
│   │   ├── Company.cs
│   │   ├── Department.cs
│   │   └── Employee.cs
│   └── DTOs/             # Data Transfer Objects
│       ├── CompanyDto.cs
│       ├── DepartmentDto.cs
│       └── EmployeeDto.cs
├── Services/             # Business logic layer
│   ├── ICompanyService.cs
│   ├── CompanyService.cs
│   └── ... (other services)
├── Mappings/             # AutoMapper profiles
│   └── MappingProfile.cs
├── Program.cs            # App configuration and DI
└── appsettings.json      # Configuration
```

## Technologies Used

- **.NET 9** - Latest .NET framework
- **ASP.NET Core Web API** - RESTful API framework
- **Entity Framework Core 9** - ORM for database access
- **PostgreSQL** - Relational database
- **Npgsql** - PostgreSQL provider for EF Core
- **AutoMapper** - Object-to-object mapping
- **OpenAPI/Swagger** - API documentation (built-in .NET 9)

## Getting Started

### Prerequisites

1. [.NET 9 SDK](https://dotnet.microsoft.com/download)
2. [PostgreSQL](https://www.postgresql.org/download/) (version 12 or higher)
3. Your favorite IDE (Visual Studio, VS Code, or Rider)

### Installation

1. Clone this repository:
```bash
git clone <your-repo-url>
cd CompanyApi
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Update the connection string in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=companydb;Username=YOUR_USERNAME;Password=YOUR_PASSWORD"
  }
}
```

## Database Setup

### 1. Create the Database

Ensure PostgreSQL is running, then create the database:

```sql
CREATE DATABASE companydb;
```

### 2. Run Migrations

Create and apply migrations:

```bash
# Add initial migration
dotnet ef migrations add InitialCreate

# Update database
dotnet ef database update
```

### 3. Verify Tables

Connect to your database and verify the following tables were created:
- `Companies`
- `Departments`
- `Employees`

## Running the Application

```bash
dotnet run
```

The API will be available at:
- HTTPS: `https://localhost:7XXX` (port varies)
- HTTP: `http://localhost:5XXX`

### Access API Documentation

Navigate to:
```
https://localhost:7XXX/openapi/v1.json
```

You can use tools like [Swagger UI](https://editor.swagger.io/) or [Scalar](https://github.com/scalar/scalar) to visualize the OpenAPI spec.

## API Endpoints

### Companies

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/companies` | Get all companies |
| GET | `/api/companies/{id}` | Get company by ID |
| POST | `/api/companies` | Create new company |
| PUT | `/api/companies/{id}` | Update company |
| DELETE | `/api/companies/{id}` | Delete company |

**Example - Create Company:**
```json
POST /api/companies
{
  "name": "Tech Corp",
  "address": "123 Main St",
  "email": "contact@techcorp.com",
  "phoneNumber": "+1-555-0100",
  "establishedDate": "2020-01-15"
}
```

### Departments

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/departments` | Get all departments |
| GET | `/api/departments/{id}` | Get department by ID |
| GET | `/api/departments/company/{companyId}` | Get departments by company |
| POST | `/api/departments` | Create new department |
| PUT | `/api/departments/{id}` | Update department |
| DELETE | `/api/departments/{id}` | Delete department |

**Example - Create Department:**
```json
POST /api/departments
{
  "name": "Engineering",
  "description": "Software development team",
  "companyId": 1
}
```

### Employees

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/employees` | Get all employees |
| GET | `/api/employees/{id}` | Get employee by ID |
| GET | `/api/employees/department/{departmentId}` | Get employees by department |
| GET | `/api/employees/company/{companyId}` | Get employees by company |
| POST | `/api/employees` | Create new employee |
| PUT | `/api/employees/{id}` | Update employee |
| DELETE | `/api/employees/{id}` | Delete employee |

**Example - Create Employee:**
```json
POST /api/employees
{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@techcorp.com",
  "phoneNumber": "+1-555-0101",
  "position": "Software Engineer",
  "salary": 85000.00,
  "hireDate": "2024-01-15",
  "departmentId": 1,
  "companyId": 1
}
```

## Adding New Entities

Follow these steps to add a new entity to the project:

### 1. Create the Entity Model

Create a new file in `Models/Entities/`:

```csharp
namespace CompanyApi.Models.Entities;

public class YourEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    // public OtherEntity OtherEntity { get; set; } = null!;
}
```

### 2. Create DTOs

Create files in `Models/DTOs/`:

```csharp
// YourEntityDto.cs
public class YourEntityDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class CreateYourEntityDto
{
    public string Name { get; set; } = string.Empty;
}

public class UpdateYourEntityDto
{
    public string? Name { get; set; }
}
```

### 3. Add to DbContext

Update `Data/ApplicationDbContext.cs`:

```csharp
public DbSet<YourEntity> YourEntities { get; set; }

protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<YourEntity>(entity =>
    {
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
    });
}
```

### 4. Create Repository

Create interface in `Data/Repositories/IYourEntityRepository.cs`:

```csharp
public interface IYourEntityRepository : IRepository<YourEntity>
{
    // Add custom methods here
}
```

Create implementation in `Data/Repositories/YourEntityRepository.cs`:

```csharp
public class YourEntityRepository : Repository<YourEntity>, IYourEntityRepository
{
    public YourEntityRepository(ApplicationDbContext context) : base(context)
    {
    }

    // Implement custom methods
}
```

### 5. Create Service

Create interface in `Services/IYourEntityService.cs`:

```csharp
public interface IYourEntityService
{
    Task<IEnumerable<YourEntityDto>> GetAllAsync();
    Task<YourEntityDto?> GetByIdAsync(int id);
    Task<YourEntityDto> CreateAsync(CreateYourEntityDto createDto);
    Task<YourEntityDto?> UpdateAsync(int id, UpdateYourEntityDto updateDto);
    Task<bool> DeleteAsync(int id);
}
```

Create implementation in `Services/YourEntityService.cs`:

```csharp
public class YourEntityService : IYourEntityService
{
    private readonly IYourEntityRepository _repository;
    private readonly IMapper _mapper;

    public YourEntityService(IYourEntityRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    // Implement interface methods
}
```

### 6. Add AutoMapper Mappings

Update `Mappings/MappingProfile.cs`:

```csharp
CreateMap<YourEntity, YourEntityDto>();
CreateMap<CreateYourEntityDto, YourEntity>();
CreateMap<UpdateYourEntityDto, YourEntity>()
    .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
```

### 7. Create Controller

Create `Controllers/YourEntitiesController.cs`:

```csharp
[ApiController]
[Route("api/[controller]")]
public class YourEntitiesController : ControllerBase
{
    private readonly IYourEntityService _service;

    public YourEntitiesController(IYourEntityService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<YourEntityDto>>> GetAll()
    {
        var entities = await _service.GetAllAsync();
        return Ok(entities);
    }

    // Add other CRUD endpoints
}
```

### 8. Register in DI Container

Update `Program.cs`:

```csharp
// Register Repository
builder.Services.AddScoped<IYourEntityRepository, YourEntityRepository>();

// Register Service
builder.Services.AddScoped<IYourEntityService, YourEntityService>();
```

### 9. Create and Run Migration

```bash
dotnet ef migrations add Add_YourEntity
dotnet ef database update
```

## Development Guidelines

### Repository Pattern
- Use repositories for all database access
- Keep repositories focused on data access only
- Add custom query methods to specific repository interfaces

### Service Layer
- All business logic goes in services
- Services should call repositories, never DbContext directly
- Keep controllers thin - delegate to services

### DTOs
- Never expose entity models directly in API responses
- Use `CreateDto` for POST requests
- Use `UpdateDto` for PUT/PATCH requests (with nullable properties)
- Use `Dto` for responses

### Validation
- Add validation attributes to DTOs
- Consider using FluentValidation for complex rules
- Return proper HTTP status codes (400, 404, 500, etc.)

### Error Handling
- Use try-catch blocks in services for expected errors
- Return null or false for not-found scenarios
- Consider implementing global exception handling middleware

### Testing
- Write unit tests for services (mock repositories)
- Write integration tests for repositories (use test database)
- Consider using xUnit, NUnit, or MSTest

## Common Commands

```bash
# Build project
dotnet build

# Run project
dotnet run

# Run with hot reload
dotnet watch run

# Create migration
dotnet ef migrations add MigrationName

# Update database
dotnet ef database update

# Rollback migration
dotnet ef database update PreviousMigrationName

# Remove last migration
dotnet ef migrations remove

# Restore packages
dotnet restore

# Clean build artifacts
dotnet clean
```

## Contributing

When contributing to this template:

1. Follow the existing code structure
2. Maintain consistent naming conventions
3. Update this README if adding new features
4. Ensure all tests pass before committing

## License

This is a template project - feel free to use it as you wish!
