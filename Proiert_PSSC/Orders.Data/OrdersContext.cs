using Microsoft.EntityFrameworkCore;
using Orders.Data.Models;
using Orders.Domain.Models;

namespace Orders.Data;

public class OrdersContext : DbContext
{
    public OrdersContext(DbContextOptions<OrdersContext> options) : base(options)
    {
    }

    public DbSet<ProductDto> Products { get; set; }
    public DbSet<OrderHeaderDto> Orders { get; set; }
    public DbSet<OrderLineDto> OrderLines { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Aici putem face configurări suplimentare dacă atributele [Table] nu sunt suficiente.
        // De exemplu, setăm cheia primară compusă sau indexi unici.
            
        modelBuilder.Entity<ProductDto>()
            .HasIndex(p => p.Code)
            .IsUnique(); // Codul produsului trebuie să fie unic
    }
}