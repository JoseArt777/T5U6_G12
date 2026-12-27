using Microsoft.EntityFrameworkCore;
using PideYa.Application.Interfaces;
using PideYa.Domain;

namespace PideYa.Infrastructure.Persistence;

public class PedidoRepositoryEf(PideYaDbContext db) : IPedidoRepository
{
    public Task<Pedido?> BuscarAsync(int id, CancellationToken ct = default)
        => db.Pedidos
            .Include(p => p.Lineas)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<List<Pedido>> DelDiaAsync(string carne, DateTime fecha, CancellationToken ct = default)
    {
        var inicio = fecha.Date;
        var fin = inicio.AddDays(1);

        return db.Pedidos
            .Include(p => p.Lineas)
            .Where(p => p.Carne == carne && p.Fecha >= inicio && p.Fecha < fin)
            .OrderByDescending(p => p.Fecha)
            .ToListAsync(ct);
    }

    public Task AgregarAsync(Pedido pedido, CancellationToken ct = default)
        => db.Pedidos.AddAsync(pedido, ct).AsTask();

    public Task GuardarAsync(CancellationToken ct = default)
        => db.SaveChangesAsync(ct);
}
