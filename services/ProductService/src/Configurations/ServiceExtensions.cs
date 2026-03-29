using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Serilog;
using ProductService.API.Infrastructure.Data;
using ProductService.API.Application.Interfaces;
using ProductService.API.Application.Services;
using ProductService.API.Infrastructure.Repositories;
using ProductService.API.Application.Mappings;
using ProductService.API.Application.Validators;

namespace ProductService.API.Configurations;

/// <summary>
/// Extension methods for service registration
/// </summary>
public static class ServiceExtensions
{
    /// <summary>
    /// Add database services
    /// </summary>
    public static IServiceCollection AddDataServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ProductDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("ProductDb");
            
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Database connection string 'ProductDb' not found in configuration.");
            }

            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelaySeconds: 10,
                    errorNumbersToAdd: null);
                sqlOptions.MigrationsAssembly("ProductService.API");
            });

#if DEBUG
            options.EnableSensitiveDataLogging();
#endif
        });

        return services;
    }

    /// <summary>
    /// Add application services
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Services
        services.AddScoped<IProductService, ProductService.API.Application.Services.ProductService>();

        // Repositories
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();

        // Validators
        services.AddValidatorsFromAssemblyContaining<CreateProductRequestValidator>();

        // AutoMapper
        services.AddAutoMapper(typeof(MappingProfile));

        return services;
    }

    /// <summary>
    /// Add API services (controllers, Swagger, etc.)
    /// </summary>
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
            {
                Title = "ProductService API",
                Version = "v1",
                Description = "Product Service API for SmartRetail Platform",
                Contact = new Microsoft.OpenApi.Models.OpenApiContact
                {
                    Name = "SmartRetail Team",
                    Email = "support@smartretail.com"
                }
            });

            var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }
        });

        // CORS
        services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", builder =>
            {
                builder.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
            });
        });

        // Response compression
        services.AddResponseCompression();

        return services;
    }

    /// <summary>
    /// Add observability services (Application Insights, Logging, etc.)
    /// </summary>
    public static IServiceCollection AddObservabilityServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Application Insights
        services.AddApplicationInsightsTelemetry(options =>
        {
            options.ConnectionString = configuration.GetConnectionString("ApplicationInsights");
        });

        // Serilog
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .Enrich.FromLogContext()
            .Enrich.WithMachineName()
            .Enrich.WithThreadId()
            .WriteTo.Console()
            .WriteTo.ApplicationInsights(
                new Microsoft.ApplicationInsights.TelemetryClient(),
                TelemetryConverter.Traces)
            .CreateLogger();

        return services;
    }

    /// <summary>
    /// Configure middlewares
    /// </summary>
    public static WebApplication ConfigureMiddlewares(this WebApplication app)
    {
        app.UseMiddleware<Middleware.GlobalExceptionHandlerMiddleware>();
        app.UseMiddleware<Middleware.RequestResponseLoggingMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "ProductService API v1");
                options.RoutePrefix = "swagger";
            });
        }

        app.UseResponseCompression();
        app.UseRouting();
        app.UseCors("AllowAll");
        app.UseAuthorization();
        
        app.MapControllers();
        app.MapHealthChecks("/health");

        return app;
    }
}
