using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using ProductService.API.Application.DTOs;
using ProductService.API.Application.Interfaces;

namespace ProductService.API.Controllers;

/// <summary>
/// Products API Controller
/// Handles HTTP requests for product operations
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly IValidator<CreateProductRequest> _createValidator;
    private readonly IValidator<UpdateProductRequest> _updateValidator;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        IProductService productService,
        IValidator<CreateProductRequest> createValidator,
        IValidator<UpdateProductRequest> updateValidator,
        ILogger<ProductsController> logger)
    {
        _productService = productService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    /// <summary>
    /// Get all products with pagination
    /// </summary>
    /// <remarks>
    /// Returns a paginated list of active products
    /// 
    /// Sample request:
    ///     GET /api/v1/products?pageNumber=1&pageSize=10
    /// </remarks>
    /// <param name="pageNumber">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 10)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paginated product list</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PaginatedProductResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllProducts(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("GET /api/v1/products?pageNumber={PageNumber}&pageSize={PageSize}", pageNumber, pageSize);

        var result = await _productService.GetPaginatedProductsAsync(pageNumber, pageSize, cancellationToken);

        return Ok(new ApiResponse<PaginatedProductResponse>
        {
            Success = true,
            Data = result,
            Message = "Products retrieved successfully"
        });
    }

    /// <summary>
    /// Get a product by ID
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///     GET /api/v1/products/{id}
    /// </remarks>
    /// <param name="id">Product ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Product details or 404 if not found</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProductById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("GET /api/v1/products/{ProductId}", id);

        var product = await _productService.GetProductByIdAsync(id, cancellationToken);

        if (product is null)
        {
            return NotFound(new ErrorResponse
            {
                Message = $"Product with ID '{id}' not found",
                Code = "PRODUCT_NOT_FOUND",
                Timestamp = DateTime.UtcNow,
                TraceId = HttpContext.TraceIdentifier
            });
        }

        return Ok(new ApiResponse<ProductResponse>
        {
            Success = true,
            Data = product,
            Message = "Product retrieved successfully"
        });
    }

    /// <summary>
    /// Get product by SKU
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///     GET /api/v1/products/sku/{sku}
    /// </remarks>
    /// <param name="sku">Product SKU</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Product details or 404 if not found</returns>
    [HttpGet("sku/{sku}")]
    [ProducesResponseType(typeof(ApiResponse<ProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProductBySku(
        [FromRoute] string sku,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("GET /api/v1/products/sku/{SKU}", sku);

        var product = await _productService.GetProductBySkuAsync(sku, cancellationToken);

        if (product is null)
        {
            return NotFound(new ErrorResponse
            {
                Message = $"Product with SKU '{sku}' not found",
                Code = "PRODUCT_NOT_FOUND",
                Timestamp = DateTime.UtcNow,
                TraceId = HttpContext.TraceIdentifier
            });
        }

        return Ok(new ApiResponse<ProductResponse>
        {
            Success = true,
            Data = product,
            Message = "Product retrieved successfully"
        });
    }

    /// <summary>
    /// Search products
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///     GET /api/v1/products/search?term=laptop&category=Electronics
    /// </remarks>
    /// <param name="term">Search term</param>
    /// <param name="category">Optional category filter</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of matching products</returns>
    [HttpGet("search")]
    [ProducesResponseType(typeof(ApiResponse<List<ProductResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchProducts(
        [FromQuery] string? term,
        [FromQuery] string? category = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("GET /api/v1/products/search?term={SearchTerm}&category={Category}", term, category);

        if (string.IsNullOrWhiteSpace(term))
        {
            return BadRequest(new ErrorResponse
            {
                Message = "Search term is required",
                Code = "INVALID_SEARCH_TERM",
                Timestamp = DateTime.UtcNow,
                TraceId = HttpContext.TraceIdentifier
            });
        }

        var results = await _productService.SearchProductsAsync(term, cancellationToken);

        if (!string.IsNullOrEmpty(category))
        {
            results = results.Where(p => p.Category == category).ToList();
        }

        return Ok(new ApiResponse<List<ProductResponse>>
        {
            Success = true,
            Data = results,
            Message = $"Found {results.Count} product(s)"
        });
    }

    /// <summary>
    /// Create a new product
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///     POST /api/v1/products
    ///     {
    ///       "name": "Laptop",
    ///       "description": "High-performance laptop",
    ///       "category": "Electronics",
    ///       "price": 999.99,
    ///       "costPrice": 600.00,
    ///       "stockQuantity": 50,
    ///       "sku": "LAPTOP-001",
    ///       "imageUrl": "https://example.com/laptop.jpg"
    ///     }
    /// </remarks>
    /// <param name="request">Product creation request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created product with 201 status code</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ProductResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateProduct(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("POST /api/v1/products - Creating product: {ProductName}", request.Name);

        // Validate request
        var validationResult = await _createValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .GroupBy(x => x.PropertyName)
                .ToDictionary(x => x.Key, x => x.Select(e => e.ErrorMessage).ToArray());

            return BadRequest(new ErrorResponse
            {
                Message = "Validation failed",
                Code = "VALIDATION_ERROR",
                Errors = errors,
                Timestamp = DateTime.UtcNow,
                TraceId = HttpContext.TraceIdentifier
            });
        }

        try
        {
            var product = await _productService.CreateProductAsync(request, "system", cancellationToken);

            return CreatedAtAction(nameof(GetProductById), new { id = product.ProductId }, 
                new ApiResponse<ProductResponse>
                {
                    Success = true,
                    Data = product,
                    Message = "Product created successfully"
                });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Product creation failed: {ErrorMessage}", ex.Message);
            return Conflict(new ErrorResponse
            {
                Message = ex.Message,
                Code = "DUPLICATE_PRODUCT",
                Timestamp = DateTime.UtcNow,
                TraceId = HttpContext.TraceIdentifier
            });
        }
    }

    /// <summary>
    /// Update a product
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///     PUT /api/v1/products/{id}
    ///     {
    ///       "name": "Updated Laptop",
    ///       "description": "Updated description",
    ///       "price": 1099.99,
    ///       "stockQuantity": 40
    ///     }
    /// </remarks>
    /// <param name="id">Product ID</param>
    /// <param name="request">Product update request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated product details</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProduct(
        [FromRoute] Guid id,
        [FromBody] UpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("PUT /api/v1/products/{ProductId}", id);

        // Validate request
        var validationResult = await _updateValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .GroupBy(x => x.PropertyName)
                .ToDictionary(x => x.Key, x => x.Select(e => e.ErrorMessage).ToArray());

            return BadRequest(new ErrorResponse
            {
                Message = "Validation failed",
                Code = "VALIDATION_ERROR",
                Errors = errors,
                Timestamp = DateTime.UtcNow,
                TraceId = HttpContext.TraceIdentifier
            });
        }

        try
        {
            var product = await _productService.UpdateProductAsync(id, request, "system", cancellationToken);

            return Ok(new ApiResponse<ProductResponse>
            {
                Success = true,
                Data = product,
                Message = "Product updated successfully"
            });
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Product update failed: {ErrorMessage}", ex.Message);
            return NotFound(new ErrorResponse
            {
                Message = ex.Message,
                Code = "PRODUCT_NOT_FOUND",
                Timestamp = DateTime.UtcNow,
                TraceId = HttpContext.TraceIdentifier
            });
        }
    }

    /// <summary>
    /// Delete a product (soft delete)
    /// </summary>
    /// <remarks>
    /// The product is marked as archived (soft delete) rather than physically removed
    /// 
    /// Sample request:
    ///     DELETE /api/v1/products/{id}
    /// </remarks>
    /// <param name="id">Product ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>204 No Content on success</returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteProduct(
        [FromRoute] Guid id,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("DELETE /api/v1/products/{ProductId}", id);

        try
        {
            await _productService.DeleteProductAsync(id, "system", cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Product deletion failed: {ErrorMessage}", ex.Message);
            return NotFound(new ErrorResponse
            {
                Message = ex.Message,
                Code = "PRODUCT_NOT_FOUND",
                Timestamp = DateTime.UtcNow,
                TraceId = HttpContext.TraceIdentifier
            });
        }
    }
}
