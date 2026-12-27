# Mini PideYa — Tarea 5 (Unidad 6) · Construir y documentar

Solución en capas **`PideYa.slnx`** implementada en **ASP.NET Core MVC (.NET 10)** con **Entity Framework Core** y **SQLite**, incluyendo las historias de usuario **HU-01** y **HU-05**, validación de formularios, patrón **PRG** (*Post → Redirect → Get*), inyección de dependencias y los 3 diagramas UML consistentes con el código.

## Integrantes — Grupo 12

| Nombre | Carné |
|---|---|
| José Alexander López López | 202100305 |
| Daniela Azucena Chinchilla López | 202300807 |
| Karvin Armaldo Lago Pérez | 202200254 |

---

## Estructura de la solución (`PideYa.slnx`)

```text
PideYa.slnx
├─ src/
│  ├─ PideYa.Web/             (MVC: Controladores, Vistas Razor, ViewModels, Program.cs/DI)
│  ├─ PideYa.Application/     (Casos de uso: PedidoService e interfaces de servicio/repositorio)
│  ├─ PideYa.Domain/          (Entidades ricas: Pedido, LineaPedido, Producto, EstadoPedido)
│  └─ PideYa.Infrastructure/  (Persistencia: PideYaDbContext EF Core + SQLite y repositorios)
└─ docs/
   └─ diagramas.md            (Código fuente Mermaid de los 3 diagramas UML)
```

### Referencias entre proyectos (`.csproj`)

- `PideYa.Web` → `PideYa.Application`, `PideYa.Infrastructure`
- `PideYa.Application` → `PideYa.Domain`
- `PideYa.Infrastructure` → `PideYa.Application`, `PideYa.Domain`

---

## Cómo ejecutar

### Requisitos
- **.NET 10 SDK**

Si `.NET 10` fue instalado con Homebrew en macOS (`brew install dotnet@10`):

```bash
export DOTNET_ROOT="/opt/homebrew/opt/dotnet@10/libexec"
export PATH="/opt/homebrew/opt/dotnet@10/bin:$PATH"
```

### Restaurar, compilar y ejecutar

```bash
dotnet restore PideYa.slnx
dotnet build PideYa.slnx
dotnet run --project src/PideYa.Web
```

Al iniciar la aplicación por primera vez, `DbInitializer.InicializarAsync` crea automáticamente la base de datos SQLite **`pideya.db`** (en `src/PideYa.Web/`) y carga datos iniciales:
- **6 productos** en el menú (5 activos y 1 inactivo para verificar que HU-01 solo muestra disponibles).
- **2 pedidos de hoy** para el carné de ejemplo `202000001`: uno en estado `Listo` (muestra **«¡Pasa a recoger!»**) y otro en estado `Pagado`.

### Rutas principales

- `/Pedidos/Crear` — **HU-01:** Armar pedido (formulario validado + `[ValidateAntiForgeryToken]` + PRG).
- `/Pedidos/Detalle/{id}` — Confirmación del pedido creado (destino del `RedirectToAction` en PRG).
- `/Pedidos/MisPedidos` — **HU-05:** Mis pedidos de hoy filtrados por carné (por defecto `202000001`).

---

## Tabla de trazabilidad por historia

| Historia | Descripción | URL · Verbo HTTP | Controlador · Acción | ViewModel | Vista Razor | Servicio · Repositorio · Entidad | Componentes |
|---|---|---|---|---|---|---|---|
| **HU-01** | Mostrar formulario para armar pedido con productos activos | `GET /Pedidos/Crear` | `PedidosController.Crear()` | `CrearPedidoVm` | `Views/Pedidos/Crear.cshtml` | `IPedidoService.ObtenerMenuActivoAsync()` → `IProductoRepository.ListarActivosAsync()` → `Producto` | `Web` → `Application` → `Infrastructure` → `Domain` |
| **HU-01** | Validar entrada, crear pedido en SQLite y aplicar PRG | `POST /Pedidos/Crear` | `PedidosController.Crear(CrearPedidoVm vm)` | `CrearPedidoVm` | Redirige (`RedirectToAction`) a `Detalle` | `IPedidoService.CrearAsync(...)` → `IPedidoRepository.AgregarAsync()` / `GuardarAsync()` → `Pedido`, `LineaPedido` | `Web` → `Application` → `Infrastructure` → `Domain` + `SQLite` |
| **HU-01** | Mostrar confirmación del pedido recién creado | `GET /Pedidos/Detalle/{id}` | `PedidosController.Detalle(int id)` | `PedidoDetalleVm`, `LineaDetalleVm` | `Views/Pedidos/Detalle.cshtml` | `IPedidoService.ObtenerPorIdAsync(id)` → `IPedidoRepository.BuscarAsync(id)` → `Pedido` | `Web` → `Application` → `Infrastructure` → `Domain` + `SQLite` |
| **HU-05** | Listar pedidos de hoy del carné activo (más reciente primero, aviso si está `Listo`) | `GET /Pedidos/MisPedidos?carne=...` | `PedidosController.MisPedidos(string? carne)` | `List<MisPedidosItemVm>` | `Views/Pedidos/MisPedidos.cshtml` | `IPedidoService.DelDiaAsync(carne)` → `IPedidoRepository.DelDiaAsync(carne, fecha)` → `Pedido`, `EstadoPedido` | `Web` → `Application` → `Infrastructure` → `Domain` + `SQLite` |

---

## Criterios cumplidos

- **HU-01 (Armar pedido):**
  - Formulario fuertemente tipado con `CrearPedidoVm` (evita *overposting*).
  - Validación en cliente (`_ValidationScriptsPartial`) y servidor (`ModelState.IsValid` + reglas de dominio).
  - Protección CSRF (`[ValidateAntiForgeryToken]`).
  - Patrón **PRG** (*Post → Redirect → Get*) hacia `/Pedidos/Detalle/{id}` para evitar duplicados al recargar.
  - Solo permite seleccionar productos con `Activo == true`.
- **HU-05 (Mis pedidos):**
  - Filtra exclusivamente los pedidos del día actual del carné consultado.
  - Ordenados del más reciente al más antiguo (`OrderByDescending(p => p.Fecha)`).
  - Muestra la insignia **«¡Pasa a recoger!»** cuando el estado es `Listo`.
  - Muestra un mensaje amable si no hay pedidos hoy.

---

## Diagramas UML

Los 3 diagramas UML de la solución están en [docs/MiniPideYa_Diagramas.pdf](docs/MiniPideYa_Diagramas.pdf):
1. Diagrama de clases MVC (`«controller»`, `«view»`, `«viewmodel»`, `«interface»`, `«service»`, `«entity»`).
2. Diagrama de componentes (`PideYa.Web`, `PideYa.Application`, `PideYa.Infrastructure`, `PideYa.Domain`, `SQLite`).
3. Diagrama de despliegue (navegador, servidor local .NET 10, artefactos y `pideya.db`).

Los archivos fuente están en [docs/diagramas.html](docs/diagramas.html) y [docs/diagramas.md](docs/diagramas.md).
