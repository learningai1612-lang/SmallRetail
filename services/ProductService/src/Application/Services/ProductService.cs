using AutoMapper;
using ProductService.API.Application.DTOs;
using ProductService.API.Application.Interfaces;
using ProductService.API.Domain.Entities;

namespace ProductService.API.Application.Services;

/// <summary>
/// Product service - Implements business logic for product operations
/// </summary>
public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<ProductService> _logger;

    public ProductService(
        IProductRepository productRepository,
        IMapper mapper,
        ILogger<ProductService> logger)
    {
        _productRepository = productRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ProductResponse?> GetProductByIdAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching product with ID: {ProductId}", productId);
        
        var product = await _productRepository.GetByIdAsync(productId, cancellationToken);
        
        if (product is null)
        {
            _logger.LogWarning("Product not found: {ProductId}", productId);
            return null;
        }

        return _mapper.Map<ProductResponse>(product);
    }

    public async Task<ProductResponse?> GetProductBySkuAsync(string sku, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching product with SKU: {SKU}", sku);
        
        var product = await _productRepository.GetBySkuAsync(sku, cancellationToken);
        
        if (product is null)
        {
            _logger.LogWarning("Product not found: SKU={SKU}", sku);
            return null;
        }

        return _mapper.Map<ProductResponse>(product);
    }

    public async Task<List<ProductResponse>> GetProductsByCategoryAsync(string category, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching products for category: {Category}", category);
        
        var products = await _productRepository.GetByCategoryAsync(category, cancellationToken);
        return _mapper.Map<List<ProductResponse>>(products);
    }

    public async Task<List<ProductResponse>> SearchProductsAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Searching products with term: {SearchTerm}", searchTerm);
        
        var products = await _productRepository.SearchAsync(searchTerm, cancellationToken);
        return _mapper.Map<List<ProductResponse>>(products);
    }

    public async Task<PaginatedProductResponse> GetPaginatedProductsAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching paginated products: PageNumber={PageNumber}, PageSize={PageSize}", pageNumber, pageSize);
        
        var (items, totalCount) = await _productRepository.GetPaginatedAsync(pageNumber, pageSize, cancellationToken);
        
        var mappedItems = _mapper.Map<List<ProductResponse>>(items);
        
        return new PaginatedProductResponse
        {
            Items = mappedItems,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }

    public async Task<ProductResponse> CreateProductAsync(CreateProductRequest request, string userId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating new product: {ProductName}", request.Name);

        // Check for duplicate SKU
        var existingProduct = await _productRepository.GetBySkuAsync(request.SKU, cancellationToken);
        if (existingProduct is not null)
        {
            _logger.LogWarning("Product with SKU {SKU} already exists", request.SKU);
            throw new InvalidOperationException($"A product with SKU '{request.SKU}' already exists.");
        }

        // Create product using factory method (enforces business rules)
        var product = Product.Create(
            request.Name,
            request.Description,
            request.Category,
            request.Price,
            request.CostPrice,
            request.StockQuantity,
            request.SKU,
            request.ImageUrl,
            userId
        );

        // Persist to database
        await _productRepository.AddAsync(product, cancellationToken);
        await _productRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Product created successfully: {ProductId}", product.ProductId);

        return _mapper.Map<ProductResponse>(product);
    }

    public async Task<ProductResponse> UpdateProductAsync(Guid productId, UpdateProductRequest request, string userId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating product: {ProductId}", productId);

        var product = await _productRepository.GetByIdAsync(productId, cancellationToken);
        if (product is null)
        {
            _logger.LogWarning("Product not found for update: {ProductId}", productId);
            throw new KeyNotFoundException($"Product with ID '{productId}' not found.");
        }

        // Update using domain method (enforces business rules)
        product.Update(request.Name, request.Description, request.Price, request.StockQuantity, userId);

        // Persist changes
        await _productRepository.UpdateAsync(product, cancellationToken);
        await _productRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Product updated successfully: {ProductId}", productId);

        return _mapper.Map<ProductResponse>(product);
    }

    public async Task DeleteProductAsync(Guid productId, string userId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Deleting product: {ProductId}", productId);

        var product = await _productRepository.GetByIdAsync(productId, cancellationToken);
        if (product is null)
        {
            _logger.LogWarning("Product not found for deletion: {ProductId}", productId);
            throw new KeyNotFoundException($"Product with ID '{productId}' not found.");
        }

        // Archive product (soft delete)
        product.Archive(userId);
        
        await _productRepository.UpdateAsync(product, cancellationToken);
        await _productRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Product archived successfully: {ProductId}", productId);
    }
}
