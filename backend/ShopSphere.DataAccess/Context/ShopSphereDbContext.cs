using Microsoft.EntityFrameworkCore;

namespace ShopSphere.DataAccess.Context;

public class ShopSphereDbContext : DbContext
{
    public ShopSphereDbContext(
        DbContextOptions<ShopSphereDbContext> options)
        : base(options)
    {
    }

    public async Task<bool> CanConnectAsync()
    {
        return await Database.CanConnectAsync();
    }
}