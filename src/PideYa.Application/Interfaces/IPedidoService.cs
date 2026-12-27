using PideYa.Domain;

namespace PideYa.Application.Interfaces;

public interface IPedidoService
{
    Task<List<Producto>> ObtenerMenuActivoAsync(CancellationToken ct = default);
    Task<int> CrearAsync(string carne, int productoId, int cantidad, CancellationToken ct = default);
    Task<List<Pedido>> DelDiaAsync(string carne, CancellationToken ct = default);
    Task<Pedido?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
}
