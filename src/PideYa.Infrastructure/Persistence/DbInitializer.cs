using Microsoft.EntityFrameworkCore;
using PideYa.Domain;

namespace PideYa.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task InicializarAsync(PideYaDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        if (!await db.Productos.AnyAsync())
        {
            var productos = new List<Producto>
            {
                new("Churrasquito estudiantil", 28.00m, activo: true),
                new("Hamburguesa clásica + papas", 32.00m, activo: true),
                new("Sándwich de pollo grillé", 24.00m, activo: true),
                new("Licuado de fresa", 15.00m, activo: true),
                new("Café americano", 10.00m, activo: true),
                new("Ensalada César (agotada)", 26.00m, activo: false)
            };

            await db.Productos.AddRangeAsync(productos);
            await db.SaveChangesAsync();
        }

        if (!await db.Pedidos.AnyAsync())
        {
            var activos = await db.Productos.Where(p => p.Activo).OrderBy(p => p.Id).ToListAsync();
            if (activos.Count >= 2)
            {
                var pedidoListo = new Pedido("202000001", DateTime.Now.AddMinutes(-25));
                pedidoListo.AgregarLinea(activos[0], 1);
                pedidoListo.MarcarPagado();
                pedidoListo.MarcarListo();

                var pedidoEnProceso = new Pedido("202000001", DateTime.Now.AddMinutes(-10));
                pedidoEnProceso.AgregarLinea(activos[1], 2);
                pedidoEnProceso.MarcarPagado();

                await db.Pedidos.AddRangeAsync(pedidoListo, pedidoEnProceso);
                await db.SaveChangesAsync();
            }
        }
    }
}
