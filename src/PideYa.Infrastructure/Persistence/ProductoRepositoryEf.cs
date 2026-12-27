using Microsoft.EntityFrameworkCore;
using PideYa.Application.Interfaces;
using PideYa.Domain;

namespace PideYa.Infrastructure.Persistence;

public class ProductoRepositoryEf(PideYaDbContext db) : IProductoRepository
{
    public Task<List<Producto>> ListarActivosAsync(CancellationToken ct = default)
        => db.Productos
            .Where(p => p.Activo)
            .OrderBy(p => p.Nombre)
            .ToListAsync(ct);

    public Task<List<Producto>> ListarTodosAsync(CancellationToken ct = default)
        => db.Productos
            .OrderBy(p => p.Nombre)
            .ToListAsync(ct);

    public Task<Producto?> BuscarAsync(int id, CancellationToken ct = default)
        => db.Productos.FirstOrDefaultAsync(p => p.Id == id, ct);
}
