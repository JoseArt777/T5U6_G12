using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PideYa.Application.Interfaces;
using PideYa.Domain;
using PideYa.Web.Models;

namespace PideYa.Web.Controllers;

public class PedidosController(IPedidoService pedidos) : Controller
{
    private const string CarnePorDefecto = "202000001";

    [HttpGet]
    public async Task<IActionResult> Crear(CancellationToken ct)
    {
        await CargarProductosAsync(ct);
        var carne = ObtenerCarneActual();
        return View(new CrearPedidoVm { Carne = carne, Cantidad = 1 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(CrearPedidoVm vm, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            await CargarProductosAsync(ct);
            return View(vm);
        }

        try
        {
            var id = await pedidos.CrearAsync(vm.Carne, vm.ProductoId, vm.Cantidad, ct);
            Response.Cookies.Append("PideYaCarne", vm.Carne.Trim(), new CookieOptions
            {
                HttpOnly = true,
                IsEssential = true,
                Expires = DateTimeOffset.Now.AddDays(7)
            });

            TempData["MensajeExito"] = $"¡Pedido #{id} creado correctamente!";
            // Patrón PRG: Post -> Redirect -> Get
            return RedirectToAction(nameof(Detalle), new { id });
        }
        catch (ReglaNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CargarProductosAsync(ct);
            return View(vm);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(int id, CancellationToken ct)
    {
        var pedido = await pedidos.ObtenerPorIdAsync(id, ct);
        if (pedido is null)
            return NotFound();

        var vm = new PedidoDetalleVm
        {
            PedidoId = pedido.Id,
            Carne = pedido.Carne,
            Fecha = pedido.Fecha,
            Estado = pedido.Estado.ToString(),
            Total = pedido.Total(),
            Lineas = pedido.Lineas.Select(l => new LineaDetalleVm
            {
                NombreProducto = l.NombreProducto,
                PrecioUnitario = l.PrecioUnitario,
                Cantidad = l.Cantidad,
                Subtotal = l.Subtotal()
            }).ToList()
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> MisPedidos(string? carne, CancellationToken ct)
    {
        var carneFiltro = string.IsNullOrWhiteSpace(carne)
            ? ObtenerCarneActual()
            : carne.Trim();

        if (!string.IsNullOrWhiteSpace(carne))
        {
            Response.Cookies.Append("PideYaCarne", carneFiltro, new CookieOptions
            {
                HttpOnly = true,
                IsEssential = true,
                Expires = DateTimeOffset.Now.AddDays(7)
            });
        }

        var lista = await pedidos.DelDiaAsync(carneFiltro, ct);

        var vm = lista
            .OrderByDescending(p => p.Fecha)
            .Select(p => new MisPedidosItemVm
            {
                PedidoId = p.Id,
                Carne = p.Carne,
                Fecha = p.Fecha,
                Estado = p.Estado.ToString(),
                Total = p.Total(),
                PuedeRecoger = p.Estado == EstadoPedido.Listo,
                ResumenLineas = string.Join(", ", p.Lineas.Select(l => $"{l.Cantidad}× {l.NombreProducto}"))
            })
            .ToList();

        ViewBag.CarneActual = carneFiltro;
        return View(vm);
    }

    private string ObtenerCarneActual()
    {
        if (User.Identity?.IsAuthenticated == true && !string.IsNullOrWhiteSpace(User.Identity.Name))
            return User.Identity.Name;

        if (Request.Cookies.TryGetValue("PideYaCarne", out var carneCookie) && !string.IsNullOrWhiteSpace(carneCookie))
            return carneCookie;

        return CarnePorDefecto;
    }

    private async Task CargarProductosAsync(CancellationToken ct)
    {
        var productos = await pedidos.ObtenerMenuActivoAsync(ct);
        ViewBag.Productos = productos
            .Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = $"{p.Nombre} — Q {p.Precio:0.00}"
            })
            .ToList();
    }
}
