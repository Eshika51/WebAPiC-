using eCommerce.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.DAL;

public class ECommApiDbContext : DbContext
{
    public ECommApiDbContext()
    {
        
    }

    public ECommApiDbContext(DbContextOptions<ECommApiDbContext> options)
    {
        
    }
    public DbSet<Cart> Carts { get; set;}
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<CartDetail> CartDetails { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if(!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseMySQL("Data Source=localhost;Port=3306;Database=ECommApi;User Id=root;Password=029906#Es");
        }
    }
}
