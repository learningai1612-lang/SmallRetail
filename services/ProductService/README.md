# ProductService - Quick Start Guide

## 1. Prerequisites
- .NET 10 SDK (download from https://dotnet.microsoft.com/download)
- SQL Server (LocalDB or Express Edition)
- Visual Studio 2022 / VS Code with C# extension

## 2. Setup Database

### Option A: Using Visual Studio Package Manager Console
```powershell
# Set default project: ProductService.API

Add-Migration InitialCreate
Update-Database
```

### Option B: Using .NET CLI
```bash
cd services/ProductService

dotnet ef migrations add InitialCreate `
  --project ProductService.API `
  --context ProductDbContext `
  --output-dir src/Infrastructure/Data/Migrations

dotnet ef database update `
  --project ProductService.API `
  --context ProductDbContext
```

## 3. Run the API
```bash
cd services/ProductService
dotnet run
```

**Output:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

## 4. Test the API

### Swagger UI (Interactive)
Navigate to: `http://localhost:5000/swagger`

### Using curl
```bash
# Create a product
curl -X POST http://localhost:5000/api/v1/products \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Laptop",
    "description": "High-performance laptop",
    "category": "Electronics",
    "price": 999.99,
    "costPrice": 600.00,
    "stockQuantity": 50,
    "sku": "LAPTOP-001"
  }'

# Get all products
curl http://localhost:5000/api/v1/products

# Get product by ID
curl http://localhost:5000/api/v1/products/{id}

# Search products
curl "http://localhost:5000/api/v1/products/search?term=laptop"
```

### Using Postman
1. Import the API collection
2. Create a new product
3. Copy ProductId from response
4. Use ProductId in subsequent requests

## 5. Project Structure

```
ProductService/
├── ProductService.API.csproj          ← Project file
├── appsettings.json                   ← Production config
├── appsettings.Development.json       ← Dev config
├── src/
│   ├── Domain/Entities/
│   │   ├── Product.cs                 ← Business logic
│   │   └── Category.cs
│   ├── Application/
│   │   ├── DTOs/                      ← Request/Response objects
│   │   ├── Services/ProductService.cs ← Business workflows
│   │   ├── Validators/                ← Input validation
│   │   ├── Interfaces/                ← Contracts
│   │   └── Mappings/                  ← DTO mappings
│   ├── Infrastructure/
│   │   ├── Data/ProductDbContext.cs   ← EF Core config
│   │   └── Repositories/              ← Data access
│   ├── Controllers/ProductsController.cs  ← HTTP endpoints
│   ├── Middleware/                    ← Global error handling
│   ├── Configurations/ServiceExtensions.cs ← DI setup
│   └── Program.cs                     ← Application entry point
├── ARCHITECTURE.md                    ← Design decisions
└── README.md                          ← This file

```

## 6. Database Schema

### Products Table
```sql
CREATE TABLE Products (
  ProductId UNIQUEIDENTIFIER PRIMARY KEY,
  Name NVARCHAR(255) NOT NULL,
  Description NVARCHAR(2000) NOT NULL,
  Category NVARCHAR(100) NOT NULL,
  Price DECIMAL(18,2) NOT NULL,
  CostPrice DECIMAL(18,2),
  SKU NVARCHAR(50) UNIQUE NOT NULL,
  StockQuantity INT DEFAULT 0,
  Status INT DEFAULT 1,  -- 1=Active, 2=Inactive, 3=Archived
  ImageUrl NVARCHAR(500),
  CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
  UpdatedAt DATETIME2 DEFAULT GETUTCDATE(),
  CreatedBy NVARCHAR(255),
  UpdatedBy NVARCHAR(255)
);

-- Indexes
CREATE INDEX IX_Product_Category ON Products(Category);
CREATE INDEX IX_Product_Status ON Products(Status);
CREATE INDEX IX_Product_CreatedAt ON Products(CreatedAt);
```

## 7. API Response Format

### Success Response (201 Created)
```json
{
  "success": true,
  "data": {
    "productId": "550e8400-e29b-41d4-a716-446655440000",
    "name": "Laptop",
    "description": "High-performance laptop",
    "category": "Electronics",
    "price": 999.99,
    "costPrice": 600.00,
    "stockQuantity": 50,
    "sku": "LAPTOP-001",
    "imageUrl": null,
    "status": "Active",
    "profitMargin": 399.99,
    "isAvailable": true,
    "createdAt": "2026-03-29T10:30:00Z",
    "updatedAt": "2026-03-29T10:30:00Z",
    "createdBy": "system",
    "updatedBy": "system"
  },
  "message": "Product created successfully"
}
```

### Error Response (400 Bad Request)
```json
{
  "message": "Validation failed",
  "code": "VALIDATION_ERROR",
  "errors": {
    "Name": ["Product name is required"],
    "Price": ["Price must be greater than zero"]
  },
  "timestamp": "2026-03-29T10:30:00Z",
  "traceId": "0HN1GKQQ8TPAB:00000001"
}
```

## 8. Key Features

✅ **Clean Architecture** - Layered design (Domain → Application → Infrastructure → API)  
✅ **Domain-Driven Design** - Business rules enforced in entities  
✅ **Repository Pattern** - Abstract data access for testability  
✅ **FluentValidation** - Comprehensive input validation  
✅ **AutoMapper** - Automatic DTO conversion  
✅ **Serilog** - Structured logging  
✅ **Application Insights** - Observability and monitoring  
✅ **Entity Framework Core 10** - Modern ORM  
✅ **Swagger/OpenAPI** - Auto-generated API documentation  
✅ **Global Exception Handling** - Consistent error responses  
✅ **Soft Delete** - Archive pattern instead of hard delete  
✅ **Pagination** - Efficient data retrieval  

## 9. Common Tasks

### Add a New Endpoint
1. Add method to `IProductService` interface
2. Implement in `ProductService` class
3. Add action to `ProductsController`
4. Add validator if input required
5. Add DTO if response format new

### Add a New Validation Rule
1. Update `ProductValidator.cs`
2. Add test case
3. Test with curl or Postman

### Access Database Directly
```bash
# Connection string for LocalDB
# Server=(localdb)\mssqllocaldb;Database=SmartRetail_ProductService;Trusted_Connection=true;

# Use SQL Server Management Studio or Azure Data Studio to query
SELECT * FROM Products;
```

### Debug Issues
1. **Check logs:** Look in console output
2. **Check DB:** Verify tables created with `SELECT * FROM Products`
3. **Check schema:** Run `dotnet ef migrations list`
4. **Check Application Insights:** Monitor telemetry

## 10. Environment-Specific Configuration

### Development
```json
{
  "ConnectionStrings": {
    "ProductDb": "Server=(localdb)\\mssqllocaldb;Database=SmartRetail_ProductService;..."
  },
  "Logging": {
    "LogLevel": {
      "Default": "Debug"
    }
  }
}
```

### Production
```json
{
  "ConnectionStrings": {
    "ProductDb": "Server=tcp:smartretail-sqldb.database.windows.net,1433;..."
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

---

**Next:** Deploy to Azure, add authentication, scale with caching 🚀
