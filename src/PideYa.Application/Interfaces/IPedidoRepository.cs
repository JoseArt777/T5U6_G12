using PideYa.Domain;

namespace PideYa.Application.Interfaces;

public interface IPedidoRepository
{
    Task<Pedido?> BuscarAsync(int id, CancellationToken ct = default);
    Task<List<Pedido>> DelDiaAsync(string carne, DateTime fecha, CancellationToken ct = default);
    Task AgregarAsync(Pedido pedido, CancellationToken ct = default);
    Task GuardarAsync(CancellationToken ct = default);
}
