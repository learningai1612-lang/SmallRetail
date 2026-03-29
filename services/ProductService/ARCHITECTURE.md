# ProductService API - Architecture & Implementation Guide

## Overview
ProductService is a .NET 10 ASP.NET Core REST API that manages product catalog operations for the SmartRetail platform.

## Technology Stack
- **Runtime:** .NET 10
- **Web Framework:** ASP.NET Core 8
- **Database:** Azure SQL Server
- **ORM:** Entity Framework Core 10
- **Validation:** FluentValidation
- **Mapping:** AutoMapper
- **Observability:** Application Insights + Serilog
- **Documentation:** Swagger/OpenAPI

## Architecture Layers

### 1. **Domain Layer** (`Domain/Entities/`)
Contains business domain models that enforce business rules:
- `Product.cs` - Product entity with factory methods and business methods
- `Category.cs` - Product category entity
- Business rules are enforced at the entity level (e.g., price > 0, stock >= 0)

**Why:** Domain-Driven Design principle - business rules live where the data lives

### 2. **Application Layer** (`Application/`)
Contains business logic and orchestrates domain models:

#### DTOs (`Application/DTOs/`)
- Request/Response objects for API contracts
- Never expose domain entities directly to clients
- Enable versioning and backwards compatibility

#### Services (`Application/Services/`)
- `ProductService.cs` - Orchestrates product operations
- Implements business workflows
- Handles logging and error handling
- Calls repositories for data access

#### Validators (`Application/Validators/`)
- `ProductValidator.cs` - FluentValidation rules
- Validates input before it reaches domain layer
- Provides user-friendly error messages

#### Interfaces (`Application/Interfaces/`)
- `IProductService` - Service contract
- `IRepository<T>`, `IProductRepository` - Data access contracts
- Enable dependency injection and mockability for testing

#### Mappings (`Application/Mappings/`)
- `MappingProfile.cs` - AutoMapper configurations
- Converts between domain entities ↔ DTOs

### 3. **Infrastructure Layer** (`Infrastructure/`)

#### Data (`Infrastructure/Data/`)
- `ProductDbContext.cs` - EF Core DbContext
- Configures entity mappings, indexes, and constraints
- Manages database schema

#### Repositories (`Infrastructure/Repositories/`)
- `Repository<T>` - Generic CRUD operations
- `ProductRepository` - Product-specific queries
- `CategoryRepository` - Category-specific queries
- Single Responsibility: Data access only

**Repository Pattern Benefits:**
- Abstracts database implementation details
- Enables testing with mock repositories
- Easy to switch between SQL, NoSQL, etc.

### 4. **API Layer** (`Controllers/`)
- `ProductsController.cs` - HTTP REST endpoints
- Handles HTTP protocol details
- Delegates business logic to services
- Returns structured API responses

### 5. **Middleware** (`Middleware/`)
- `GlobalExceptionHandlerMiddleware` - Centralized error handling
- `RequestResponseLoggingMiddleware` - Telemetry tracking

## API Endpoints

### Products
```
GET    /api/v1/products                  - Get paginated products
GET    /api/v1/products/{id}              - Get product by ID
GET    /api/v1/products/sku/{sku}         - Get product by SKU
GET    /api/v1/products/search             - Search products
POST   /api/v1/products                   - Create product
PUT    /api/v1/products/{id}               - Update product
DELETE /api/v1/products/{id}               - Delete product (soft delete)
```

## Entity Relationships & Indexes

### Product Table
```sql
Products
├── ProductId (PK, GUID)
├── Name (VARCHAR 255, NOT NULL)
├── Description (VARCHAR 2000, NOT NULL)
├── Category (VARCHAR 100, NOT NULL) →  IX_Product_Category
├── Price (DECIMAL 18,2)
├── CostPrice (DECIMAL 18,2)
├── SKU (VARCHAR 50, UNIQUE) → IX_Product_SKU
├── StockQuantity (INT)
├── Status (INT enum) → IX_Product_Status
├── ImageUrl (VARCHAR 500)
├── CreatedAt (DateTime) → IX_Product_CreatedAt
├── UpdatedAt (DateTime)
├── CreatedBy (VARCHAR 255)
└── UpdatedBy (VARCHAR 255)
```

**Indexes:**
- `IX_Product_SKU` - UNIQUE: Fast SKU lookups
- `IX_Product_Category` - Fast category queries
- `IX_Product_Status` - Filter active products
- `IX_Product_CreatedAt` - Sort by creation time

## Data Flow

### Create Product Flow
```
1. Client POST /api/v1/products
   ↓
2. ProductsController validates request with CreateProductRequestValidator
   ↓
3. ProductService.CreateProductAsync called
   ↓
4. Check duplicate SKU via ProductRepository.GetBySkuAsync
   ↓
5. Create Product entity using factory method (enforces business rules)
   ↓
6. ProductRepository.AddAsync (mark for insert)
   ↓
7. ProductRepository.SaveChangesAsync (EF Core commits to DB)
   ↓
8. AutoMapper converts Product → ProductResponse DTO
   ↓
9. Return 201 Created with product data
```

### Get Product Flow
```
1. Client GET /api/v1/products/search?term=laptop
   ↓
2. ProductsController validates parameters
   ↓
3. ProductService.SearchProductsAsync called
   ↓
4. ProductRepository.SearchAsync (queries DB)
   ↓
5. AutoMapper converts List<Product> → List<ProductResponse>
   ↓
6. Return 200 OK with results
```

## Microservice Patterns Applied

### 1. **Database Per Service**
- ProductService owns the Product DB
- No direct cross-service DB access
- Each service manages its own schema
- **Why:** Service autonomy, independent scaling

### 2. **Repository Pattern**
- Abstract data access behind interfaces
- Single source of truth for queries
- Easy to mock for testing
- **Why:** Separation of concerns, testability

### 3. **Domain-Driven Design**
- Business rules in domain entities (Product.Create())
- Ubiquitous language (Product, Category)
- Value objects (SKU, Price as decimals)
- **Why:** Code reflects real business domain

### 4. **Clean Architecture**
- Layers: Domain → Application → Infrastructure → Controllers
- Each layer has a single responsibility
- High-level policies don't depend on low-level details
- **Why:** Testability, maintainability, flexibility

### 5. **Soft Delete Pattern**
- Products marked as "Archived" instead of deleted
- Maintains referential integrity
- Provides audit trail
- **Why:** Compliance, data recovery, historical data

### 6. **CQRS Concept**
- Read: GetPaginated, Search (optimized queries)
- Write: Create, Update, Delete (with validation)
- **Why:** Performance optimization, scale reads and writes independently

## Business Rules Enforced

### Product Creation
- ✅ Name is required and max 255 chars
- ✅ Price > 0 (positive)
- ✅ SKU is unique
- ✅ Stock quantity >= 0
- ✅ Cost price < selling price
- ✅ Status defaults to Active

### Product Updates
- ✅ Cannot change SKU
- ✅ Cannot set price ≤ 0
- ✅ Cannot have negative stock
- ✅ Track UpdatedAt timestamp

### Product Queries
- ✅ Only return Active products (except admin queries)
- ✅ Support pagination (prevent large data transfers)
- ✅ Support filtering by category, status
- ✅ Support full-text search

## Error Handling

### Validation Errors (400 Bad Request)
```json
{
  "message": "Validation failed",
  "code": "VALIDATION_ERROR",
  "errors": {
    "Name": ["Product name is required"],
    "Price": ["Price must be greater than zero"]
  },
  "timestamp": "2026-03-29T10:00:00Z",
  "traceId": "0HN1GKQQ8TPAB:00000001"
}
```

### Not Found (404)
```json
{
  "message": "Product with ID 'xx' not found",
  "code": "PRODUCT_NOT_FOUND",
  "timestamp": "2026-03-29T10:00:00Z",
  "traceId": "0HN1GKQQ8TPAB:00000001"
}
```

### Duplicate SKU (409 Conflict)
```json
{
  "message": "A product with SKU 'LAPTOP-001' already exists",
  "code": "DUPLICATE_PRODUCT",
  "timestamp": "2026-03-29T10:00:00Z",
  "traceId": "0HN1GKQQ8TPAB:00000001"
}
```

## Application Insights Integration

### Events Tracked
- **HTTP_Request** - Every HTTP request with method, path, status code, duration
- **HTTP_Request_Error** - Failures with exception details
- **Product_Created** - Product creation events
- **Product_Updated** - Product update events

### Metrics Collected
- Request duration (latency)
- Exception rates
- Dependency success rates (database calls)
- Custom business metrics

### Querying Insights
```kusto
traces
| where customDimensions.ServiceName == "ProductService"
| where timestamp > ago(1h)
| project timestamp, message, severityLevel
```

## Logging

### Serilog Configuration
- **Console sink** - Logs to console (Development)
- **Application Insights sink** - Logs to Insights (Production)
- **Structured logging** - Logs include context (ProductId, UserId, etc.)

### Log Levels
- `Debug` - Development environment (detailed info)
- `Information` - General flow (service started, product created)
- `Warning` - Unexpected situations (product not found)
- `Error` - Failures (database errors, validation failures)

## Running Locally

### Prerequisites
- .NET 10 SDK
- SQL Server (LocalDB or Express)
- Visual Studio 2022 or VS Code

### Step 1: Setup Database
```bash
# Update appsettings.Development.json with connection string

# Create initial migration
dotnet ef migrations add InitialCreate \
  --project ProductService.API \
  --context ProductDbContext \
  --output-dir src/Infrastructure/Data/Migrations

# Apply migration to database
dotnet ef database update \
  --project ProductService.API \
  --context ProductDbContext
```

### Step 2: Run API
```bash
cd services/ProductService
dotnet run
```

### Step 3: Access Swagger UI
Navigate to: `http://localhost:5000/swagger`

## Testing

### Unit Tests Example
```csharp
[Fact]
public async Task CreateProduct_WithValidRequest_ReturnsCreatedProduct()
{
    // Arrange
    var request = new CreateProductRequest 
    { 
        Name = "Laptop", 
        Price = 999.99 
    };
    var mockRepository = new Mock<IProductRepository>();
    
    // Act
    var service = new ProductService(mockRepository, mapper, logger);
    var result = await service.CreateProductAsync(request, "test-user");
    
    // Assert
    Assert.NotNull(result);
    Assert.Equal("Laptop", result.Name);
    mockRepository.Verify(x => x.SaveChangesAsync(), Times.Once);
}
```

### Integration Tests Example
```csharp
[Fact]
public async Task GET_Products_Returns200WithPaginatedData()
{
    // Using WebApplicationFactory
    var client = _factory.CreateClient();
    
    var response = await client.GetAsync("/api/v1/products?pageNumber=1&pageSize=10");
    
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    var content = await response.Content.ReadAsAsync<ApiResponse<PaginatedProductResponse>>();
    Assert.NotNull(content.Data);
    Assert.True(content.Success);
}
```

## Performance Considerations

### Query Optimization
- ✅ Indexed columns for filters (Category, Status, SKU)
- ✅ Pagination to avoid large result sets
- ✅ Projection to select only needed columns (future optimization)
- ✅ Eager loading of related entities (if applicable)

### Caching Strategy (Future)
- Cache product list (TTL: 1 hour)
- Cache featured products (TTL: 24 hours)
- Invalidate cache on product updates

### Database Optimization
- ✅ Connection pooling enabled
- ✅ Retry logic for transient failures
- ✅ Indexes on frequently queried columns
- ✅ Proper data types (DECIMAL for money, not FLOAT)

## Security Considerations

### Current Implementation
- ✅ Input validation on all requests
- ✅ Exception handling (no stack traces to client)
- ✅ CORS enabled (configure for production)
- ✅ HTTPS required in production

### Future Enhancements
- [ ] API authentication (Azure AD)
- [ ] Authorization (role-based access control)
- [ ] API KEY throttling
- [ ] SQL injection prevention (EF Core already does this)
- [ ] CORS restriction to specific domains
- [ ] HTTPS enforcement
- [ ] Content Security Policy headers

## Deployment

### Development Deployment
```bash
# Build
dotnet build

# Run tests
dotnet test

# Publish
dotnet publish -c Release -o ./publish

# Docker
docker build -t productservice:latest .
docker run -p 5000:80 productservice:latest
```

### Production Deployment (Azure)
1. Build Docker image
2. Push to Azure Container Registry
3. Deploy to App Service or Container Instances
4. Configure environment variables (DB connection, App Insights key)
5. Run migrations on deployment
6. Health check: GET /health

## Troubleshooting

### Common Issues

**Q: Connection string error**
- A: Check `appsettings.Development.json` has valid LocalDB connection

**Q: Migration fails**
- A: Delete Migrations folder, run `Add-Migration InitialCreate` again

**Q: Swagger UI not loading**
- A: Ensure `UseSwagger()` middleware is configured in Program.cs

**Q: 500 Internal Server Error**
- A: Check Application Insights or console logs for exception details

## Next Steps

1. ✅ Complete ProductService
2. ⏳ Add unit tests (xUnit)
3. ⏳ Setup CI/CD pipeline (GitHub Actions)
4. ⏳ Deploy to Azure App Service
5. ⏳ Configure Application Insights monitoring
6. ⏳ Add API authentication (Azure AD)
7. ⏳ Scale with caching layer (Redis)

---

**Last Updated:** March 29, 2026  
**Status:** ProductService End-to-End Built ✅
