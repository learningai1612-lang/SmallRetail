namespace ProductService.API.Application.Interfaces;

using ProductService.API.Application.DTOs;

/// <summary>
/// Product service interface - Business logic for products
/// </summary>
public interface IProductService
{
    Task<ProductResponse?> GetProductByIdAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<ProductResponse?> GetProductBySkuAsync(string sku, CancellationToken cancellationToken = default);
    Task<List<ProductResponse>> GetProductsByCategoryAsync(string category, CancellationToken cancellationToken = default);
    Task<List<ProductResponse>> SearchProductsAsync(string searchTerm, CancellationToken cancellationToken = default);
    Task<PaginatedProductResponse> GetPaginatedProductsAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<ProductResponse> CreateProductAsync(CreateProductRequest request, string userId, CancellationToken cancellationToken = default);
    Task<ProductResponse> UpdateProductAsync(Guid productId, UpdateProductRequest request, string userId, CancellationToken cancellationToken = default);
    Task DeleteProductAsync(Guid productId, string userId, CancellationToken cancellationToken = default);
}
