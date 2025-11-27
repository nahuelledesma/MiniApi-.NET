using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniApi.Middleware;
using MiniApi.Data;
using MiniApi.Repositories;
using MiniApi.Service;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ---------------------
// SERILOG CONFIGURATION
// ---------------------
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt",
                  rollingInterval: RollingInterval.Day,
                  retainedFileCountLimit: 10)
    .CreateLogger();

builder.Host.UseSerilog();

// ---------------------
// SERVICES
// ---------------------
builder.Services.AddControllers();

// Custom validation error formatting
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var problem = new ValidationProblemDetails(context.ModelState)
        {
            Title = "Request validation failed",
            Status = StatusCodes.Status400BadRequest,
            Instance = context.HttpContext.Request.Path
        };

        return new BadRequestObjectResult(problem)
        {
            ContentTypes = { "application/problem+json" }
        };
    };
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core - SQLite
var connectionString = builder.Configuration.GetConnectionString("Default")
                       ?? builder.Configuration["ConnectionStrings:Default"]
                       ?? "Data Source=products.db";

builder.Services.AddDbContext<ProductDbContext>(options =>
    options.UseSqlite(connectionString)
);

// Dependency injection: use scoped lifetimes for EF-backed components
builder.Services.AddScoped<IProductRepository, ProductRepositoryEF>();
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

// ---------------------
// MIDDLEWARE PIPELINE
// ---------------------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Global exception handler (muy importante)
app.UseMiddleware<ExceptionMiddleware>();

// HTTPS redirection (opcional si tu localhost molesta)
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Required for Serilog cleanup
try
{
    Log.Information("Starting application...");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}