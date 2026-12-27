namespace PideYa.Web.Models;

public class PedidoDetalleVm
{
    public int PedidoId { get; init; }
    public string Carne { get; init; } = string.Empty;
    public DateTime Fecha { get; init; }
    public string Estado { get; init; } = string.Empty;
    public decimal Total { get; init; }
    public List<LineaDetalleVm> Lineas { get; init; } = [];
}

public class LineaDetalleVm
{
    public string NombreProducto { get; init; } = string.Empty;
    public decimal PrecioUnitario { get; init; }
    public int Cantidad { get; init; }
    public decimal Subtotal { get; init; }
}
