namespace PideYa.Web.Models;

public class MisPedidosItemVm
{
    public int PedidoId { get; init; }
    public string Carne { get; init; } = string.Empty;
    public DateTime Fecha { get; init; }
    public string Estado { get; init; } = string.Empty;
    public decimal Total { get; init; }
    public bool PuedeRecoger { get; init; }
    public string ResumenLineas { get; init; } = string.Empty;
}
