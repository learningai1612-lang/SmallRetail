using Microsoft.EntityFrameworkCore;
using ProductService.API.Domain.Entities;

namespace ProductService.API.Infrastructure.Data;

/// <summary>
/// Product Database Context - EF Core DbContext for ProductService
/// Manages all entity configurations and database operations
/// </summary>
public class ProductDbContext : DbContext
{
    public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Product entity
        var productBuilder = modelBuilder.Entity<Product>();
        
        productBuilder.HasKey(p => p.ProductId);
        
        productBuilder.Property(p => p.ProductId)
            .HasConversion(x => x.ToString(), x => Guid.Parse(x));
        
        productBuilder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(255);
        
        productBuilder.Property(p => p.Description)
            .IsRequired()
            .HasMaxLength(2000);
        
        productBuilder.Property(p => p.Category)
            .IsRequired()
            .HasMaxLength(100);
        
        productBuilder.Property(p => p.SKU)
            .IsRequired()
            .HasMaxLength(50);
        
        productBuilder.Property(p => p.Price)
            .HasColumnType("decimal(18,2)");
        
        productBuilder.Property(p => p.CostPrice)
            .HasColumnType("decimal(18,2)");
        
        productBuilder.Property(p => p.ImageUrl)
            .HasMaxLength(500);
        
        productBuilder.Property(p => p.Status)
            .HasConversion<int>();
        
        productBuilder.Property(p => p.CreatedBy)
            .HasMaxLength(255);
        
        productBuilder.Property(p => p.UpdatedBy)
            .HasMaxLength(255);

        // Add indexes for performance
        productBuilder.HasIndex(p => p.SKU)
            .IsUnique()
            .HasDatabaseName("IX_Product_SKU");
        
        productBuilder.HasIndex(p => p.Category)
            .HasDatabaseName("IX_Product_Category");
        
        productBuilder.HasIndex(p => p.Status)
            .HasDatabaseName("IX_Product_Status");
        
        productBuilder.HasIndex(p => p.CreatedAt)
            .HasDatabaseName("IX_Product_CreatedAt");

        // Configure Category entity
        var categoryBuilder = modelBuilder.Entity<Category>();
        
        categoryBuilder.HasKey(c => c.CategoryId);
        
        categoryBuilder.Property(c => c.CategoryId)
            .HasConversion(x => x.ToString(), x => Guid.Parse(x));
        
        categoryBuilder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);
        
        categoryBuilder.Property(c => c.Description)
            .HasMaxLength(500);
    }
}
