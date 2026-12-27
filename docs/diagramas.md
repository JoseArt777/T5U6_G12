# Diagramas UML — Mini PideYa (Tarea 5 · Unidad 6)

Los tres diagramas están alineados con los nombres exactos de proyectos, clases, interfaces, vistas, métodos y artefactos de la solución **`PideYa.slnx`**.

**Integrantes — Grupo 12:**
- José Alexander López López — `202100305`
- Daniela Azucena Chinchilla López — `202300807`
- Karvin Armaldo Lago Pérez — `202200254`

---

## 1. Diagrama de clases MVC

```mermaid
classDiagram
    class CrearCshtml["Crear.cshtml"] {
        <<view>>
        @model CrearPedidoVm
    }
    class DetalleCshtml["Detalle.cshtml"] {
        <<view>>
        @model PedidoDetalleVm
    }
    class MisPedidosCshtml["MisPedidos.cshtml"] {
        <<view>>
        @model List~MisPedidosItemVm~
    }

    class PedidosController {
        <<controller>>
        -IPedidoService pedidos
        +Crear() Task~IActionResult~
        +Crear(vm: CrearPedidoVm) Task~IActionResult~
        +Detalle(id: int) Task~IActionResult~
        +MisPedidos(carne: string?) Task~IActionResult~
    }

    class CrearPedidoVm {
        <<viewmodel>>
        +Carne: string
        +ProductoId: int
        +Cantidad: int
    }
    class PedidoDetalleVm {
        <<viewmodel>>
        +PedidoId: int
        +Carne: string
        +Fecha: DateTime
        +Estado: string
        +Total: decimal
        +Lineas: List~LineaDetalleVm~
    }
    class MisPedidosItemVm {
        <<viewmodel>>
        +PedidoId: int
        +Carne: string
        +Fecha: DateTime
        +Estado: string
        +Total: decimal
        +PuedeRecoger: bool
        +ResumenLineas: string
    }

    class IPedidoService {
        <<interface>>
        +ObtenerMenuActivoAsync() Task~List~Producto~~
        +CrearAsync(carne: string, productoId: int, cantidad: int) Task~int~
        +DelDiaAsync(carne: string) Task~List~Pedido~~
        +ObtenerPorIdAsync(id: int) Task~Pedido?~
    }
    class PedidoService {
        <<service>>
        -IPedidoRepository pedidoRepository
        -IProductoRepository productoRepository
        +ObtenerMenuActivoAsync() Task~List~Producto~~
        +CrearAsync(carne: string, productoId: int, cantidad: int) Task~int~
        +DelDiaAsync(carne: string) Task~List~Pedido~~
        +ObtenerPorIdAsync(id: int) Task~Pedido?~
    }

    class IPedidoRepository {
        <<interface>>
        +BuscarAsync(id: int) Task~Pedido?~
        +DelDiaAsync(carne: string, fecha: DateTime) Task~List~Pedido~~
        +AgregarAsync(pedido: Pedido) Task
        +GuardarAsync() Task
    }
    class IProductoRepository {
        <<interface>>
        +ListarActivosAsync() Task~List~Producto~~
        +ListarTodosAsync() Task~List~Producto~~
        +BuscarAsync(id: int) Task~Producto?~
    }
    class PedidoRepositoryEf {
        <<repository>>
        -PideYaDbContext db
    }
    class ProductoRepositoryEf {
        <<repository>>
        -PideYaDbContext db
    }

    class Pedido {
        <<entity>>
        +Id: int
        +Carne: string
        +Fecha: DateTime
        +Estado: EstadoPedido
        +AgregarLinea(producto: Producto, cantidad: int)
        +MarcarPagado()
        +MarcarListo()
        +Total() decimal
    }
    class LineaPedido {
        <<entity>>
        +Id: int
        +PedidoId: int
        +ProductoId: int
        +NombreProducto: string
        +PrecioUnitario: decimal
        +Cantidad: int
        +Subtotal() decimal
    }
    class Producto {
        <<entity>>
        +Id: int
        +Nombre: string
        +Precio: decimal
        +Activo: bool
        +Activar()
        +Desactivar()
        +CambiarEstado()
    }
    class EstadoPedido {
        <<enumeration>>
        Creado
        Pagado
        Listo
        Entregado
    }

    PedidosController ..> CrearCshtml : «render»
    PedidosController ..> DetalleCshtml : «render»
    PedidosController ..> MisPedidosCshtml : «render»
    PedidosController ..> CrearPedidoVm : «create»
    PedidosController ..> PedidoDetalleVm : «create»
    PedidosController ..> MisPedidosItemVm : «create»
    PedidosController ..> IPedidoService : «use»

    PedidoService ..|> IPedidoService
    PedidoService ..> IPedidoRepository : «use»
    PedidoService ..> IProductoRepository : «use»
    PedidoService ..> Pedido : «use»

    PedidoRepositoryEf ..|> IPedidoRepository
    ProductoRepositoryEf ..|> IProductoRepository

    Pedido *-- "1..*" LineaPedido : contiene
    Pedido --> EstadoPedido
    LineaPedido ..> Producto : copia datos
```

---

## 2. Diagrama de componentes

Las flechas coinciden exactamente con las referencias `<ProjectReference>` de los archivos `.csproj` dentro de `PideYa.slnx`.

```mermaid
flowchart LR
    Web["«component»\nPideYa.Web\n(Controladores · Vistas Razor · ViewModels · DI)"]
    App["«component»\nPideYa.Application\n(PedidoService · Interfaces)"]
    Infra["«component»\nPideYa.Infrastructure\n(PideYaDbContext · Repositorios EF Core)"]
    Domain["«component»\nPideYa.Domain\n(Pedido · LineaPedido · Producto · EstadoPedido)"]
    SQLite[("«external»\nSQLite\n(pideya.db)")]

    Web -->|"IPedidoService"| App
    Web -.->|"Registro DI en Program.cs"| Infra
    App -->|"«use»"| Domain
    Infra -->|"IPedidoRepository · IProductoRepository"| App
    Infra -.->|"«use»"| Domain
    Infra -->|"EF Core SQLite"| SQLite
```

---

## 3. Diagrama de despliegue

```mermaid
flowchart LR
    subgraph Device["«device»\nLaptop / Celular del estudiante"]
        subgraph Browser["«executionEnvironment»\nNavegador Web (HTML · CSS · JS)"]
            ClientUI["Interfaz Razor renderizada\n(jQuery Validation + Bootstrap)"]
        end
    end

    subgraph Host["«node»\nMáquina local / Servidor (macOS, Linux o Windows)"]
        subgraph Runtime["«executionEnvironment»\nASP.NET Core 10 Runtime (Kestrel)"]
            WebDll["«artifact»\nPideYa.Web.dll + 3 DLL\n(Application, Domain, Infrastructure)"]
            Settings["«artifact»\nappsettings.json"]
            Wwwroot["«artifact»\nwwwroot/"]
        end

        subgraph Storage["«node»\nSistema de archivos local"]
            DbFile[("«artifact»\npideya.db (SQLite)")]
        end
    end

    Browser <-->|"«HTTP»"| Runtime
    Runtime <-->|"Microsoft.Data.Sqlite"| DbFile
```
