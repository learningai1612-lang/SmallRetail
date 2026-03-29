namespace ProductService.API.Domain.Entities;

/// <summary>
/// Product entity - Core business domain model
/// Represents a product in the SmartRetail platform
/// </summary>
public class Product
{
    public Guid ProductId { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Category { get; set; } = null!;
    public decimal Price { get; set; }
    public decimal CostPrice { get; set; }
    public int StockQuantity { get; set; }
    public string SKU { get; set; } = null!;
    public string? ImageUrl { get; set; }
    public ProductStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// Constructor - Private for EF Core
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA1050:Declare types in namespaces")]
#pragma warning disable CS8618
    private Product() { }
#pragma warning restore CS8618

    /// <summary>
    /// Factory method for creating a new product
    /// Enforces business rules at creation time
    /// </summary>
    public static Product Create(string name, string description, string category, decimal price, 
        decimal costPrice, int stockQuantity, string sku, string? imageUrl, string createdBy)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name cannot be empty", nameof(name));
        
        if (price <= 0)
            throw new ArgumentException("Product price must be greater than zero", nameof(price));
        
        if (stockQuantity < 0)
            throw new ArgumentException("Stock quantity cannot be negative", nameof(stockQuantity));

        return new Product
        {
            ProductId = Guid.NewGuid(),
            Name = name,
            Description = description,
            Category = category,
            Price = price,
            CostPrice = costPrice,
            StockQuantity = stockQuantity,
            SKU = sku,
            ImageUrl = imageUrl,
            Status = ProductStatus.Active,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = createdBy,
            UpdatedBy = createdBy
        };
    }

    /// <summary>
    /// Update product details
    /// </summary>
    public void Update(string name, string description, decimal price, int stockQuantity, string updatedBy)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name cannot be empty", nameof(name));

        if (price <= 0)
            throw new ArgumentException("Product price must be greater than zero", nameof(price));

        Name = name;
        Description = description;
        Price = price;
        StockQuantity = stockQuantity;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = updatedBy;
    }

    /// <summary>
    /// Archive a product (soft delete pattern)
    /// </summary>
    public void Archive(string archivedBy)
    {
        Status = ProductStatus.Archived;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = archivedBy;
    }

    /// <summary>
    /// Check if product is available for purchase
    /// </summary>
    public bool IsAvailable() => Status == ProductStatus.Active && StockQuantity > 0;

    /// <summary>
    /// Calculate profit margin
    /// </summary>
    public decimal GetProfitMargin() => Price - CostPrice;
}

/// <summary>
/// Product status enumeration
/// </summary>
public enum ProductStatus
{
    Active = 1,
    Inactive = 2,
    Archived = 3,
    Discontinued = 4
}
