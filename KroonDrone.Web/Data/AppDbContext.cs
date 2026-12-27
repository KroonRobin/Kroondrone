using KroonDrone.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace KroonDrone.Web.Data;

// The connection between the C# classes and the SQLite database
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Post> Posts => Set<Post>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Two posts can never have the same URL
        modelBuilder.Entity<Post>().HasIndex(p => p.Slug).IsUnique();
    }
}
