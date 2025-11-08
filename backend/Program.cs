using backend.Data;
using backend.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// 🔗 Read connection string from configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// 🧩 Register DbContext (EF Core + MySQL)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));


// 💉 Add your application services (Dependency Injection)
// disini dimana anda akan ineject interface ke service class .
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IReportService, ReportService>();

// 🌐 Add controllers and configure JSON serialization options
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Use camelCase JSON naming (recommended for frontend)
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;

        // Optional: pretty-print JSON for readability (useful for debugging)
        options.JsonSerializerOptions.WriteIndented = true;

        // Optional: ignore null values in JSON output
        options.JsonSerializerOptions.DefaultIgnoreCondition =
            System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });

// 📘 Swagger / API docs
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseDeveloperExceptionPage();
// 🧰 Middleware pipeline

app.UseSwagger();
app.UseSwaggerUI();


app.UseHttpsRedirection();
app.UseAuthorization();

// 🔗 Map controllers (API endpoints)
app.MapControllers();
app.UseExceptionHandler(c =>
{
    c.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";
        var error = new
        {
            message = context.Features.Get<IExceptionHandlerFeature>()?.Error.Message,
            stackTrace = context.Features.Get<IExceptionHandlerFeature>()?.Error.StackTrace
        };
        await context.Response.WriteAsJsonAsync(error);
    });
});
// 🚀 Run the app
app.Run();