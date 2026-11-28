using Microsoft.EntityFrameworkCore;
using ShopSphere.Domain.Entities;
namespace ShopSphere.DataAccess.Context;

public class ShopSphereDbContext : DbContext
{
    public ShopSphereDbContext(
        DbContextOptions<ShopSphereDbContext> options)
        : base(options)
    {
    }
    public DbSet<Product> Products { get; set; }
}