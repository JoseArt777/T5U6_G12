namespace PideYa.Domain;

public class Pedido
{
    private readonly List<LineaPedido> _lineas = [];

    public int Id { get; private set; }
    public string Carne { get; private set; } = string.Empty;
    public DateTime Fecha { get; private set; }
    public EstadoPedido Estado { get; private set; } = EstadoPedido.Creado;
    public IReadOnlyCollection<LineaPedido> Lineas => _lineas.AsReadOnly();

    private Pedido() { }

    public Pedido(string carne, DateTime fecha)
    {
        if (string.IsNullOrWhiteSpace(carne))
            throw new ReglaNegocioException("El carné del estudiante es obligatorio.");

        Carne = carne.Trim();
        Fecha = fecha;
        Estado = EstadoPedido.Creado;
    }

    public void AgregarLinea(Producto producto, int cantidad)
    {
        if (Estado != EstadoPedido.Creado)
            throw new ReglaNegocioException("Solo se pueden agregar productos a un pedido en estado Creado.");

        _lineas.Add(new LineaPedido(producto, cantidad));
    }

    public void MarcarPagado()
    {
        if (_lineas.Count == 0)
            throw new ReglaNegocioException("No se puede pagar un pedido sin productos.");
        if (Estado != EstadoPedido.Creado)
            throw new ReglaNegocioException("Solo un pedido creado puede marcarse como pagado.");

        Estado = EstadoPedido.Pagado;
    }

    public void MarcarListo()
    {
        if (Estado != EstadoPedido.Pagado)
            throw new ReglaNegocioException("Solo un pedido pagado puede marcarse como listo.");

        Estado = EstadoPedido.Listo;
    }

    public decimal Total() => _lineas.Sum(l => l.Subtotal());
}
