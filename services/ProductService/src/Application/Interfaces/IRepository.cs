namespace ProductService.API.Application.Interfaces;

/// <summary>
/// Repository interface - Generic CRUD operations
/// </summary>
public interface IRepository<T, TId> where T : class
{
    Task<T?> GetByIdAsync(TId id, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);
    Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(TId id, CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Product repository interface - Product-specific operations
/// </summary>
public interface IProductRepository : IRepository<Domain.Entities.Product, Guid>
{
    Task<Domain.Entities.Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default);
    Task<IEnumerable<Domain.Entities.Product>> GetByCategoryAsync(string category, CancellationToken cancellationToken = default);
    Task<IEnumerable<Domain.Entities.Product>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
    Task<(IEnumerable<Domain.Entities.Product> items, int totalCount)> GetPaginatedAsync(
        int pageNumber, 
        int pageSize, 
        CancellationToken cancellationToken = default);
    Task<IEnumerable<Domain.Entities.Product>> GetActiveProductsAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Category repository interface
/// </summary>
public interface ICategoryRepository : IRepository<Domain.Entities.Category, Guid>
{
    Task<Domain.Entities.Category?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<IEnumerable<Domain.Entities.Category>> GetActiveAsync(CancellationToken cancellationToken = default);
}
