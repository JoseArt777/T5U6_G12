using PideYa.Application.Interfaces;
using PideYa.Domain;

namespace PideYa.Application.Services;

public class PedidoService(
    IPedidoRepository pedidoRepository,
    IProductoRepository productoRepository) : IPedidoService
{
    public Task<List<Producto>> ObtenerMenuActivoAsync(CancellationToken ct = default)
        => productoRepository.ListarActivosAsync(ct);

    public async Task<int> CrearAsync(string carne, int productoId, int cantidad, CancellationToken ct = default)
    {
        var producto = await productoRepository.BuscarAsync(productoId, ct)
            ?? throw new ReglaNegocioException("El producto seleccionado no existe.");

        var pedido = new Pedido(carne, DateTime.Now);
        pedido.AgregarLinea(producto, cantidad);

        await pedidoRepository.AgregarAsync(pedido, ct);
        await pedidoRepository.GuardarAsync(ct);

        return pedido.Id;
    }

    public Task<List<Pedido>> DelDiaAsync(string carne, CancellationToken ct = default)
        => pedidoRepository.DelDiaAsync(carne.Trim(), DateTime.Today, ct);

    public Task<Pedido?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
        => pedidoRepository.BuscarAsync(id, ct);
}
