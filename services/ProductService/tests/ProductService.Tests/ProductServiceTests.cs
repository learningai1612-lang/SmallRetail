using Moq;
using Xunit;
using FluentAssertions;
using AutoMapper;
using ProductService.API.Application.DTOs;
using ProductService.API.Application.Services;
using ProductService.API.Application.Interfaces;
using ProductService.API.Domain.Entities;
using ProductService.API.Application.Mappings;
using Microsoft.Extensions.Logging;

namespace ProductService.Tests.Application.Services;

/// <summary>
/// Unit tests for ProductService business logic
/// </summary>
public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _mockProductRepository;
    private readonly Mock<ILogger<ProductService.API.Application.Services.ProductService>> _mockLogger;
    private readonly IMapper _mapper;
    private readonly ProductService.API.Application.Services.ProductService _productService;

    public ProductServiceTests()
    {
        _mockProductRepository = new Mock<IProductRepository>();
        _mockLogger = new Mock<ILogger<ProductService.API.Application.Services.ProductService>>();
        
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = configuration.CreateMapper();
        
        _productService = new ProductService.API.Application.Services.ProductService(
            _mockProductRepository,
            _mapper,
            _mockLogger
        );
    }

    #region CreateProductAsync Tests

    [Fact]
    public async Task CreateProductAsync_WithValidRequest_ReturnsCreatedProduct()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = "Test Laptop",
            Description = "High-performance laptop",
            Category = "Electronics",
            Price = 999.99m,
            CostPrice = 600.00m,
            StockQuantity = 50,
            SKU = "LAPTOP-001",
            ImageUrl = "https://example.com/laptop.jpg"
        };

        _mockProductRepository
            .Setup(x => x.GetBySkuAsync(request.SKU, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product)null!);

        _mockProductRepository
            .Setup(x => x.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(It.IsAny<Product>());

        _mockProductRepository
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _productService.CreateProductAsync(request, "test-user");

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Test Laptop");
        result.Price.Should().Be(999.99m);
        result.Status.Should().Be("Active");
        result.IsAvailable.Should().BeTrue();
        
        _mockProductRepository.Verify(x => x.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
        _mockProductRepository.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateProductAsync_WithDuplicateSku_ThrowsInvalidOperationException()
    {
        // Arrange
        var existingProduct = Product.Create(
            "Existing Laptop",
            "Description",
            "Electronics",
            1000m,
            600m,
            10,
            "LAPTOP-001",
            null,
            "system"
        );

        var request = new CreateProductRequest
        {
            Name = "New Laptop",
            Description = "Description",
            Category = "Electronics",
            Price = 999.99m,
            CostPrice = 600.00m,
            StockQuantity = 50,
            SKU = "LAPTOP-001",
            ImageUrl = null
        };

        _mockProductRepository
            .Setup(x => x.GetBySkuAsync(request.SKU, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingProduct);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _productService.CreateProductAsync(request, "test-user")
        );

        _mockProductRepository.Verify(x => x.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion

    #region GetProductByIdAsync Tests

    [Fact]
    public async Task GetProductByIdAsync_WithValidId_ReturnsProduct()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var product = Product.Create(
            "Laptop",
            "Description",
            "Electronics",
            999.99m,
            600m,
            50,
            "LAPTOP-001",
            null,
            "system"
        );

        _mockProductRepository
            .Setup(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        // Act
        var result = await _productService.GetProductByIdAsync(productId);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("Laptop");
        result.SKU.Should().Be("LAPTOP-001");
    }

    [Fact]
    public async Task GetProductByIdAsync_WithInvalidId_ReturnsNull()
    {
        // Arrange
        var productId = Guid.NewGuid();

        _mockProductRepository
            .Setup(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product)null!);

        // Act
        var result = await _productService.GetProductByIdAsync(productId);

        // Assert
        result.Should().BeNull();
    }

    #endregion

    #region UpdateProductAsync Tests

    [Fact]
    public async Task UpdateProductAsync_WithValidData_UpdatesProduct()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var product = Product.Create(
            "Laptop",
            "Description",
            "Electronics",
            999.99m,
            600m,
            50,
            "LAPTOP-001",
            null,
            "system"
        );

        var updateRequest = new UpdateProductRequest
        {
            Name = "Updated Laptop",
            Description = "Updated Description",
            Price = 1099.99m,
            StockQuantity = 40
        };

        _mockProductRepository
            .Setup(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        _mockProductRepository
            .Setup(x => x.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(It.IsAny<Product>());

        _mockProductRepository
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _productService.UpdateProductAsync(productId, updateRequest, "test-user");

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Updated Laptop");
        result.Price.Should().Be(1099.99m);
        result.StockQuantity.Should().Be(40);
    }

    [Fact]
    public async Task UpdateProductAsync_WithNonExistentId_ThrowsKeyNotFoundException()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var updateRequest = new UpdateProductRequest
        {
            Name = "Updated Laptop",
            Description = "Updated Description",
            Price = 1099.99m,
            StockQuantity = 40
        };

        _mockProductRepository
            .Setup(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product)null!);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _productService.UpdateProductAsync(productId, updateRequest, "test-user")
        );
    }

    #endregion

    #region DeleteProductAsync Tests

    [Fact]
    public async Task DeleteProductAsync_WithValidId_ArchivesProduct()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var product = Product.Create(
            "Laptop",
            "Description",
            "Electronics",
            999.99m,
            600m,
            50,
            "LAPTOP-001",
            null,
            "system"
        );

        _mockProductRepository
            .Setup(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        _mockProductRepository
            .Setup(x => x.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(It.IsAny<Product>());

        _mockProductRepository
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        await _productService.DeleteProductAsync(productId, "test-user");

        // Assert
        _mockProductRepository.Verify(x => x.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
        _mockProductRepository.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region GetPaginatedProductsAsync Tests

    [Fact]
    public async Task GetPaginatedProductsAsync_WithValidParameters_ReturnsPaginatedData()
    {
        // Arrange
        var product1 = Product.Create("Laptop", "Desc", "Electronics", 999.99m, 600m, 50, "LAPTOP-001", null, "system");
        var product2 = Product.Create("Phone", "Desc", "Electronics", 599.99m, 300m, 100, "PHONE-001", null, "system");

        _mockProductRepository
            .Setup(x => x.GetPaginatedAsync(1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<Product> { product1, product2 }, 2));

        // Act
        var result = await _productService.GetPaginatedProductsAsync(1, 10);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);
        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(10);
        result.TotalPages.Should().Be(1);
    }

    #endregion
}
