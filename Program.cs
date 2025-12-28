using eCommerce.Api.Models;
using ECommerce.Api.DAL;
using ECommerce.Api.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer(); // REQUIRED
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Ecommerce API",
        Version = "v1"
    });

    // XML comments (optional)
    var xmlFile = "ECommerceApi.xml"; // exactly the generated file name
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);
 });

builder.Services.AddDbContext<ECommApiDbContext>(options =>
{
    options.UseMySQL(builder.Configuration.GetConnectionString("ECommApiConStr"));
});

builder.Services.AddScoped<ICommonRepository<Product>, CommonRepository<Product>>();
builder.Services.AddScoped<ICommonRepository<Category>, CommonRepository<Category>>();
builder.Services.AddScoped<ICommonRepository<Cart>, CommonRepository<Cart>>();
builder.Services.AddScoped<ICommonRepository<CartDetail>, CommonRepository<CartDetail>>();
builder.Services.AddScoped<ICommonRepository<Customer>, CommonRepository<Customer>>();



var app = builder.Build();

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Ecommerce API v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
