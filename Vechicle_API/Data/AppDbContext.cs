using Microsoft.EntityFrameworkCore;
using System.Numerics;
using Vechicle_API.Entities;
namespace Vechicle_API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
       : base(options)
    {
    }
    public DbSet<Vechicle> Vechicle { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

    }
}
