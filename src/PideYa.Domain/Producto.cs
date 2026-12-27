namespace PideYa.Domain;

public class Producto
{
    public int Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public decimal Precio { get; private set; }
    public bool Activo { get; private set; } = true;

    private Producto() { }

    public Producto(string nombre, decimal precio, bool activo = true)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ReglaNegocioException("El nombre del producto es obligatorio.");
        if (precio <= 0)
            throw new ReglaNegocioException("El precio debe ser mayor que cero.");

        Nombre = nombre.Trim();
        Precio = precio;
        Activo = activo;
    }

    public void Activar() => Activo = true;

    public void Desactivar() => Activo = false;

    public void CambiarEstado() => Activo = !Activo;
}
