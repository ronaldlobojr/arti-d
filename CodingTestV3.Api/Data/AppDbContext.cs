
using Microsoft.EntityFrameworkCore;

namespace CodingTestV3.Api;

public class AppDbContext : DbContext{

public DbSet<Order> Orders { get; set; }
public DbSet<Product> Products {get;set;}

public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }


  protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
           modelBuilder.Entity<Order>()
            .HasMany(o => o.Products)
            .WithOne()
            .HasForeignKey(p => p.OrderId)
            .OnDelete(DeleteBehavior.Cascade);;
    }       

}