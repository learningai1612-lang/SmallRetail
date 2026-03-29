# ProductService API - OpenAPI Specification

## Base URL
```
Development: http://localhost:5000/api/v1
Production: https://smartretail-api.azurewebsites.net/api/v1
```

## Authentication
Currently: No authentication (development mode)  
Production: Azure AD Bearer tokens (TODO)

---

## Endpoints

### 1. Get All Products (Paginated)
```http
GET /products?pageNumber=1&pageSize=10
```

**Query Parameters:**
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| pageNumber | integer | No | Page number (default: 1) |
| pageSize | integer | No | Items per page (default: 10) |

**Response (200 OK):**
```json
{
  "success": true,
  "data": {
    "items": [
      {
        "productId": "550e8400-e29b-41d4-a716-446655440000",
        "name": "Laptop",
        "description": "High-performance laptop",
        "category": "Electronics",
        "price": 999.99,
        "costPrice": 600.00,
        "stockQuantity": 50,
        "sku": "LAPTOP-001",
        "status": "Active",
        "isAvailable": true,
        "profitMargin": 399.99,
        "createdAt": "2026-03-29T10:30:00Z",
        "updatedAt": "2026-03-29T10:30:00Z",
        "createdBy": "system",
        "updatedBy": "system"
      }
    ],
    "totalCount": 100,
    "pageNumber": 1,
    "pageSize": 10,
    "totalPages": 10,
    "hasPreviousPage": false,
    "hasNextPage": true
  },
  "message": "Products retrieved successfully"
}
```

---

### 2. Get Product by ID
```http
GET /products/{id}
```

**Path Parameters:**
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| id | UUID | Yes | Product ID |

**Response (200 OK):**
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
    "status": "Active",
    "isAvailable": true,
    "profitMargin": 399.99,
    "createdAt": "2026-03-29T10:30:00Z",
    "updatedAt": "2026-03-29T10:30:00Z",
    "createdBy": "system",
    "updatedBy": "system"
  },
  "message": "Product retrieved successfully"
}
```

**Response (404 Not Found):**
```json
{
  "message": "Product with ID 'xxx' not found",
  "code": "PRODUCT_NOT_FOUND",
  "timestamp": "2026-03-29T10:30:00Z",
  "traceId": "0HN1GKQQ8TPAB:00000001"
}
```

---

### 3. Get Product by SKU
```http
GET /products/sku/{sku}
```

**Path Parameters:**
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| sku | string | Yes | Product SKU |

**Example:**
```http
GET /products/sku/LAPTOP-001
```

**Response:** Same as "Get Product by ID"

---

### 4. Search Products
```http
GET /products/search?term=laptop&category=Electronics
```

**Query Parameters:**
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| term | string | Yes | Search term (name or description) |
| category | string | No | Filter by category |

**Response (200 OK):**
```json
{
  "success": true,
  "data": [
    {
      "productId": "550e8400-e29b-41d4-a716-446655440000",
      "name": "Laptop",
      "description": "High-performance laptop",
      "category": "Electronics",
      "price": 999.99,
      "costPrice": 600.00,
      "stockQuantity": 50,
      "sku": "LAPTOP-001",
      "status": "Active",
      "isAvailable": true,
      "profitMargin": 399.99,
      "createdAt": "2026-03-29T10:30:00Z",
      "updatedAt": "2026-03-29T10:30:00Z",
      "createdBy": "system",
      "updatedBy": "system"
    }
  ],
  "message": "Found 1 product(s)"
}
```

**Response (400 Bad Request):**
```json
{
  "message": "Search term is required",
  "code": "INVALID_SEARCH_TERM",
  "timestamp": "2026-03-29T10:30:00Z",
  "traceId": "0HN1GKQQ8TPAB:00000001"
}
```

---

### 5. Create Product
```http
POST /products
Content-Type: application/json
```

**Request Body:**
```json
{
  "name": "Laptop",
  "description": "High-performance laptop for professionals",
  "category": "Electronics",
  "price": 999.99,
  "costPrice": 600.00,
  "stockQuantity": 50,
  "sku": "LAPTOP-001",
  "imageUrl": "https://example.com/laptop.jpg"
}
```

**Response (201 Created):**
```json
{
  "success": true,
  "data": {
    "productId": "550e8400-e29b-41d4-a716-446655440000",
    "name": "Laptop",
    "description": "High-performance laptop for professionals",
    "category": "Electronics",
    "price": 999.99,
    "costPrice": 600.00,
    "stockQuantity": 50,
    "sku": "LAPTOP-001",
    "imageUrl": "https://example.com/laptop.jpg",
    "status": "Active",
    "isAvailable": true,
    "profitMargin": 399.99,
    "createdAt": "2026-03-29T10:30:00Z",
    "updatedAt": "2026-03-29T10:30:00Z",
    "createdBy": "system",
    "updatedBy": "system"
  },
  "message": "Product created successfully"
}
```

**Response (400 Bad Request - Validation Error):**
```json
{
  "message": "Validation failed",
  "code": "VALIDATION_ERROR",
  "errors": {
    "Name": ["Product name is required"],
    "Price": ["Price must be greater than zero"],
    "SKU": ["SKU must contain only uppercase letters, numbers, hyphens, and underscores"]
  },
  "timestamp": "2026-03-29T10:30:00Z",
  "traceId": "0HN1GKQQ8TPAB:00000001"
}
```

**Response (409 Conflict - Duplicate SKU):**
```json
{
  "message": "A product with SKU 'LAPTOP-001' already exists",
  "code": "DUPLICATE_PRODUCT",
  "timestamp": "2026-03-29T10:30:00Z",
  "traceId": "0HN1GKQQ8TPAB:00000001"
}
```

---

### 6. Update Product
```http
PUT /products/{id}
Content-Type: application/json
```

**Path Parameters:**
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| id | UUID | Yes | Product ID |

**Request Body:**
```json
{
  "name": "Updated Laptop",
  "description": "Updated description",
  "price": 1099.99,
  "stockQuantity": 40
}
```

**Response (200 OK):**
```json
{
  "success": true,
  "data": {
    "productId": "550e8400-e29b-41d4-a716-446655440000",
    "name": "Updated Laptop",
    "description": "Updated description",
    "category": "Electronics",
    "price": 1099.99,
    "costPrice": 600.00,
    "stockQuantity": 40,
    "sku": "LAPTOP-001",
    "status": "Active",
    "isAvailable": true,
    "profitMargin": 499.99,
    "createdAt": "2026-03-29T10:30:00Z",
    "updatedAt": "2026-03-29T10:35:00Z",
    "createdBy": "system",
    "updatedBy": "system"
  },
  "message": "Product updated successfully"
}
```

**Response (404 Not Found):**
```json
{
  "message": "Product with ID 'xxx' not found",
  "code": "PRODUCT_NOT_FOUND",
  "timestamp": "2026-03-29T10:30:00Z",
  "traceId": "0HN1GKQQ8TPAB:00000001"
}
```

---

### 7. Delete Product (Soft Delete)
```http
DELETE /products/{id}
```

**Path Parameters:**
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| id | UUID | Yes | Product ID |

**Response (204 No Content):**
```
[Empty body]
```

**Response (404 Not Found):**
```json
{
  "message": "Product with ID 'xxx' not found",
  "code": "PRODUCT_NOT_FOUND",
  "timestamp": "2026-03-29T10:30:00Z",
  "traceId": "0HN1GKQQ8TPAB:00000001"
}
```

---

## Status Codes

| Status | Description |
|--------|-------------|
| 200 | OK - Request successful |
| 201 | Created - Resource created successfully |
| 204 | No Content - Request successful, no content to return |
| 400 | Bad Request - Invalid input or validation failed |
| 404 | Not Found - Resource not found |
| 409 | Conflict - Resource already exists (e.g., duplicate SKU) |
| 500 | Internal Server Error - Unexpected server error |

---

## Data Types & Validation

### Product Status
- `Active` - Available for purchase
- `Inactive` - Not available for purchase
- `Archived` - Marked as deleted (soft delete)
- `Discontinued` - No longer produced

### Validation Rules
```
Name:
  - Required
  - Max 255 characters

Description:
  - Required
  - Max 2000 characters

Category:
  - Required
  - Max 100 characters

Price:
  - Required
  - Must be > 0
  - Decimal with 2 places (e.g., 999.99)

CostPrice:
  - Optional
  - Must be >= 0
  - Must be < Sales Price
  - Decimal with 2 places

StockQuantity:
  - Required
  - Must be >= 0

SKU:
  - Required
  - Max 50 characters
  - Unique (no duplicates)
  - Only uppercase letters, numbers, hyphens, underscores
  - Pattern: ^[A-Z0-9\-_]+$

ImageUrl:
  - Optional
  - Max 500 characters
  - Valid URL if provided
```

---

## Pagination

**Request:**
```http
GET /products?pageNumber=2&pageSize=20
```

**Response:**
```json
{
  "success": true,
  "data": {
    "items": [...],
    "totalCount": 100,
    "pageNumber": 2,
    "pageSize": 20,
    "totalPages": 5,
    "hasPreviousPage": true,
    "hasNextPage": true
  },
  "message": "Products retrieved successfully"
}
```

**Pagination Formula:**
```
totalPages = ceil(totalCount / pageSize)
offset = (pageNumber - 1) * pageSize
```

---

## Filtering & Search

### By Category
```http
GET /products/search?term=laptop&category=Electronics
```

### By Price Range (Future)
```http
GET /products/search?minPrice=500&maxPrice=1500
```

### Full-Text Search
```http
GET /products/search?term=gaming
```
Searches in: Name, Description

---

## Error Response Format

```json
{
  "message": "Human-readable error message",
  "code": "MACHINE_READABLE_CODE",
  "errors": {
    "fieldName": ["Error message 1", "Error message 2"]
  },
  "timestamp": "2026-03-29T10:30:00.123Z",
  "traceId": "0HN1GKQQ8TPAB:00000001"
}
```

**Common Error Codes:**
- `VALIDATION_ERROR` - Input validation failed
- `PRODUCT_NOT_FOUND` - Product doesn't exist
- `DUPLICATE_PRODUCT` - Product with SKU already exists
- `INVALID_SEARCH_TERM` - Search term is empty
- `INTERNAL_SERVER_ERROR` - Unexpected server error

---

## Examples with cURL

### Create Product
```bash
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
```

### Get All Products
```bash
curl http://localhost:5000/api/v1/products?pageNumber=1&pageSize=10
```

### Search Products
```bash
curl "http://localhost:5000/api/v1/products/search?term=laptop"
```

### Update Product
```bash
curl -X PUT http://localhost:5000/api/v1/products/{id} \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Updated Laptop",
    "description": "Updated description",
    "price": 1099.99,
    "stockQuantity": 40
  }'
```

### Delete Product
```bash
curl -X DELETE http://localhost:5000/api/v1/products/{id}
```

---

## Rate Limiting (Future)

Not implemented yet. Planned:
- 1000 requests per minute per user
- 429 Too Many Requests on limit exceeded

---

## Versioning Strategy

Current: `v1`

Versioning in URL path (used):
```
/api/v1/products
/api/v2/products (future)
```

---

**API Version:** 1.0.0  
**Last Updated:** March 29, 2026  
**Status:** Complete ✅
