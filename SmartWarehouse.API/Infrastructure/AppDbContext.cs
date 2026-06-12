using Microsoft.EntityFrameworkCore;
using SmartWarehouse.API.Domain;

namespace SmartWarehouse.API.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
}