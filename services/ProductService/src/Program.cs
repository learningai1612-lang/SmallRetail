using Serilog;
using ProductService.API.Configurations;
using ProductService.API.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
builder.Host.UseSerilog();

// Add services
builder.Services
    .AddDataServices(builder.Configuration)
    .AddApplicationServices()
    .AddApiServices(builder.Configuration)
    .AddObservabilityServices(builder.Configuration)
    .AddHealthChecks()
    .AddDbContextCheck<ProductDbContext>();

// Build application
var app = builder.Build();

// Apply migrations and seed data
using (var scope = app.Services.CreateScope())
{
    try
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<ProductDbContext>();
        
        // Apply pending migrations
        if (dbContext.Database.GetPendingMigrations().Any())
        {
            app.Logger.LogInformation("Applying pending migrations...");
            dbContext.Database.Migrate();
            app.Logger.LogInformation("Migrations applied successfully");
        }
        else
        {
            app.Logger.LogInformation("No pending migrations");
        }
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "An error occurred while applying migrations");
        throw;
    }
}

// Configure middleware pipeline
app.ConfigureMiddlewares();

app.Run();

public partial class Program { }
