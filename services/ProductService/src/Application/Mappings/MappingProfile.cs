using AutoMapper;
using ProductService.API.Application.DTOs;
using ProductService.API.Domain.Entities;

namespace ProductService.API.Application.Mappings;

/// <summary>
/// AutoMapper profile for DTOs
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Product mappings
        CreateMap<Product, ProductResponse>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.IsAvailable, opt => opt.MapFrom(src => src.IsAvailable()))
            .ForMember(dest => dest.ProfitMargin, opt => opt.MapFrom(src => src.GetProfitMargin()));

        CreateMap<CreateProductRequest, Product>()
            .ConstructUsing((src, context) => Product.Create(
                src.Name,
                src.Description,
                src.Category,
                src.Price,
                src.CostPrice,
                src.StockQuantity,
                src.SKU,
                src.ImageUrl,
                "System"
            ));

        // Category mappings
        CreateMap<Category, CategoryResponse>();
        CreateMap<CreateCategoryRequest, Category>()
            .ConstructUsing(src => Category.Create(src.Name, src.Description));
    }
}

public class CategoryResponse
{
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}

public class CreateCategoryRequest
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
}
