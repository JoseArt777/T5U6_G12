namespace PideYa.Domain;

public class LineaPedido
{
    public int Id { get; private set; }
    public int PedidoId { get; private set; }
    public int ProductoId { get; private set; }
    public string NombreProducto { get; private set; } = string.Empty;
    public decimal PrecioUnitario { get; private set; }
    public int Cantidad { get; private set; }

    private LineaPedido() { }

    public LineaPedido(Producto producto, int cantidad)
    {
        if (producto is null)
            throw new ReglaNegocioException("El producto es obligatorio.");
        if (!producto.Activo)
            throw new ReglaNegocioException($"El producto '{producto.Nombre}' no está disponible.");
        if (cantidad < 1 || cantidad > 10)
            throw new ReglaNegocioException("La cantidad debe estar entre 1 y 10 unidades.");

        ProductoId = producto.Id;
        NombreProducto = producto.Nombre;
        PrecioUnitario = producto.Precio;
        Cantidad = cantidad;
    }

    public decimal Subtotal() => PrecioUnitario * Cantidad;
}
