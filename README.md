# Diseño de Clases – Sistema de Cadetería

## 1. Relación por Composición y por Agregación
- **Relaciones**:  
  - **Cliente – Pedido**: Composición 
  - **Cadetería – Cadete**: agregacion
  - **Cadete – Pedido**: Agregacion

---

## 2. Métodos sugeridos

### Clase **Cadetería**
- `AgregarCadete(Cadete cadete)`
- `EliminarCadete(int idCadete)`
- `AsignarPedido(int idPedido, int idCadete)`
- `ReasignarPedido(int idPedido, int nuevoIdCadete)`
- `ObtenerInformeJornada()`
- `ListarPedidos()`
- `CalcularTotalGanado()`

### Clase **Cadete**
- `AgregarPedido(Pedido pedido)`
- `EliminarPedido(int idPedido)`
- `CalcularJornal()`
- `ListaPedidosAsignados()`
- `CambiarEstadoPedido(int idPedido, EstadoPedido nuevoEstado)`

---

## 3. Principios de Abstracción y Ocultamiento

### Cadetería
- **Privados** (`private`):
  - Campos: `ListadoCadetes`
- **Públicos** (`public`):
  - Operaciones de alta, baja, modificación y generación de reportes.

### Cadete
- **Privados**:
  - Campos: `ListadoPedidos`
  - Métodos auxiliares para búsqueda interna de pedidos.
- **Públicos**:
  - Métodos de gestión de pedidos y cálculo de jornal.

### Pedido
- **Privados**:
  - Campos internos como `Importe` si no debe modificarse fuera de la clase.
- **Públicos**:
  - Métodos para cambiar estado, consultar datos.


---

## 4. Constructores

### Cliente
```csharp
public Cliente(string nombre, string telefono, Direccion datosReferenciaDireccion) { ... }
public Pedido(int numPedido, DateTime fecha, decimal importe, Cliente cliente, Direccion direccionEntrega) { ... }
public Cadete(int id, string nombre, string telefono) { ... }
public Cadeteria(int id, string nombre, string telefono, List<Cadete> listadoCadetes) { ... }

