using Microsoft.EntityFrameworkCore;
using PideYa.Domain;

namespace PideYa.Infrastructure.Persistence;

public class PideYaDbContext(DbContextOptions<PideYaDbContext> options) : DbContext(options)
{
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<LineaPedido> LineasPedido => Set<LineaPedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("Productos");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nombre).IsRequired().HasMaxLength(120);
            entity.Property(p => p.Precio).HasPrecision(10, 2);
            entity.Property(p => p.Activo).IsRequired();
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.ToTable("Pedidos");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Carne).IsRequired().HasMaxLength(20);
            entity.Property(p => p.Fecha).IsRequired();
            entity.Property(p => p.Estado).HasConversion<string>().IsRequired().HasMaxLength(20);

            entity.HasMany(p => p.Lineas)
                .WithOne()
                .HasForeignKey(l => l.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Navigation(p => p.Lineas)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<LineaPedido>(entity =>
        {
            entity.ToTable("LineasPedido");
            entity.HasKey(l => l.Id);
            entity.Property(l => l.NombreProducto).IsRequired().HasMaxLength(120);
            entity.Property(l => l.PrecioUnitario).HasPrecision(10, 2);
            entity.Property(l => l.Cantidad).IsRequired();
        });
    }
}
