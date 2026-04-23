using Microsoft.EntityFrameworkCore;
using TestShopping.Model;
using Attribute = TestShopping.Model.Attribute;

namespace TestShopping.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }
    public DbSet<ProductType> ProductTypes { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Attribute> Attributes { get; set; }
    public DbSet<ProductAttribute> ProductAttributes { get; set; }
}