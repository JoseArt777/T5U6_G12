using PideYa.Domain;

namespace PideYa.Application.Interfaces;

public interface IProductoRepository
{
    Task<List<Producto>> ListarActivosAsync(CancellationToken ct = default);
    Task<List<Producto>> ListarTodosAsync(CancellationToken ct = default);
    Task<Producto?> BuscarAsync(int id, CancellationToken ct = default);
}
