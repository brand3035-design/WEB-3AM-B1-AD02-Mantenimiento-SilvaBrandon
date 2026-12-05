# AD02 – CRUD de mantenimientos de vehículos · AutoControl 360

**Instituto Superior Tecnológico Cordillera** – Desarrollo de Software
Programación Web 1 – Unidad 1 – Práctica 2
**Estudiante:** Brandon Silva · **Paralelo:** 3AM

Continuación del AD01 (*AutoControl 360*). El frontend del taller se adaptó a **ASP.NET Core MVC** y ahora las
solicitudes de mantenimiento se guardan en **SQL Server** mediante **ADO.NET**, con arquitectura de **tres capas**.

---

## Tecnologías

- ASP.NET Core MVC (.NET 10) – C#
- SQL Server 2022 + ADO.NET (`Microsoft.Data.SqlClient`)
- HTML, CSS, Bootstrap 5, Bootstrap Icons, JavaScript
- Validación con DataAnnotations + jQuery Validation (cliente) y reglas en la capa de negocio (servidor)

## Estructura del proyecto (tres capas)

```
WEB-3AM-B1-AD02-Mantenimiento-SilvaBrandon/
├── AutoControl360.slnx
├── README.md
├── REGISTRO_IA.md
├── Registro_Prompts_y_Fuentes_AD02_SilvaBrandon.docx
└── AutoControl360/
    ├── Controllers/                  ← PRESENTACIÓN
    │   ├── HomeController.cs           (inicio con resumen y catálogos)
    │   └── MantenimientosController.cs (CRUD + cambiar estado)
    ├── Views/                        ← PRESENTACIÓN (.cshtml)
    │   ├── Home/ (Index, Catalogos)
    │   ├── Mantenimientos/ (Index, Crear, Editar, Eliminar, _Formulario)
    │   └── Shared/ (_Layout, _Mensajes, ...)
    ├── wwwroot/ (css/site.css, js/site.js, lib/bootstrap...)
    ├── Business/Services/            ← NEGOCIO
    │   ├── MantenimientoService.cs     (reglas y validaciones)
    │   └── CatalogoService.cs          (vehículos y tipos para los combobox)
    ├── Data/                         ← DATOS
    │   ├── ConexionBD.cs               (lee la cadena de appsettings.json)
    │   └── Repositories/               (ADO.NET con consultas parametrizadas)
    ├── Models/ (Vehiculo, TipoMantenimiento, Mantenimiento, ViewModels...)
    ├── Database/AutoControl360DB.sql ← script de la base de datos
    ├── appsettings.json
    └── Program.cs                    (inyección de dependencias)
```

Flujo: **Vista → Controller → Service (valida) → Repository (SQL) → SQL Server**.

## Base de datos

| Tabla | Campos |
|---|---|
| `Vehiculos` | Id (PK), Placa (**UNIQUE**), Marca, Modelo, Anio, Kilometraje |
| `TiposMantenimiento` | Id (PK), Nombre (UNIQUE), Descripcion |
| `Mantenimientos` | Id (PK), IdVehiculo (FK), IdTipoMantenimiento (FK), Fecha, Hora, Kilometraje, Estado, Observaciones |

Relaciones 1:N: un vehículo y un tipo de mantenimiento pueden tener varios mantenimientos.
Restricciones: `CHECK` de kilometraje ≥ 0, año entre 1950 y 2100 y estado dentro de
(*Pendiente, En proceso, Finalizado, Cancelado*). El script carga 6 vehículos, 6 tipos y 3 mantenimientos de ejemplo.

---

## Instalación y ejecución

### Requisitos
- Visual Studio 2022/2026 con la carga de trabajo **ASP.NET y desarrollo web** (.NET 10 SDK)
- SQL Server (probado en SQL Server 2022, instancia `localhost\SQL2022`) y SQL Server Management Studio (SSMS)

### 1. Clonar el repositorio
```bash
git clone https://github.com/brand3035-design/WEB-3AM-B1-AD02-Mantenimiento-SilvaBrandon.git
```

### 2. Crear la base de datos
1. Abrir **SSMS** y conectarse a la instancia (por ejemplo `localhost\SQL2022`) con Autenticación de Windows.
2. Abrir el archivo `AutoControl360/Database/AutoControl360DB.sql`.
3. Ejecutarlo completo (**F5**). Se crea la base `AutoControl360DB` con sus tablas y datos iniciales.

### 3. Configurar la cadena de conexión
En `AutoControl360/appsettings.json` cambiar el nombre del servidor si su instancia es distinta
(por ejemplo `localhost\\SQLEXPRESS`):

```json
"ConnectionStrings": {
  "ConexionSQL": "Server=localhost\\SQL2022;Database=AutoControl360DB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

> Se usa Autenticación de Windows, por eso no hay usuario ni contraseña en el repositorio.
> En JSON la barra invertida se escribe doble: `localhost\\SQL2022`.

### 4. Ejecutar
1. Abrir `AutoControl360.slnx` en Visual Studio.
2. Visual Studio restaura automáticamente el paquete NuGet `Microsoft.Data.SqlClient`.
3. Presionar **F5** (o el botón ▶ *https*).

También desde consola:
```bash
cd AutoControl360
dotnet run
```

---

## Funcionalidades

- **Registrar** solicitud de mantenimiento (vehículo, tipo de servicio, fecha, hora, kilometraje, estado y observaciones).
- **Listar** mostrando la **placa** y el **nombre del tipo** (INNER JOIN), no solo los IDs. Filtro por texto y estado con JavaScript.
- **Editar**: recupera el registro por su ID y deja seleccionados los valores actuales en los combobox.
- **Cambiar estado** directamente desde el listado.
- **Eliminar** con página de confirmación (GET) y eliminación por POST con token antifalsificación.
- **Combobox cargados desde la BD**: Vehículo (muestra placa, guarda `IdVehiculo`) y Tipo de mantenimiento (muestra nombre, guarda `IdTipoMantenimiento`). El estado se maneja con radio buttons.
- Mensajes de **éxito / error** con alertas de Bootstrap.

### Validaciones
| Regla | Cliente | Servidor |
|---|---|---|
| Campos obligatorios | ✔ | ✔ (DataAnnotations + ModelState) |
| Kilometraje no negativo (0 – 2.000.000) | ✔ | ✔ (`MantenimientoService`) |
| Fecha entre 01/01/2000 y un año desde hoy | – | ✔ |
| Hora dentro del horario del taller (07:00 – 19:00) | – | ✔ |
| Vehículo y tipo de mantenimiento existen (FK) | – | ✔ (consulta a la BD) |
| Estado permitido | – | ✔ + `CHECK` en SQL |
| Observaciones ≤ 500 caracteres | ✔ | ✔ |

Si hay errores de validación, los catálogos se vuelven a cargar desde la BD para que los combobox no queden vacíos.

---

## Casos de prueba

| N.º | Prueba | Cómo se realiza | Resultado esperado |
|---|---|---|---|
| 1 | Cambiar un catálogo en SQL | En SSMS: `INSERT INTO TiposMantenimiento (Nombre, Descripcion) VALUES ('Cambio de batería', 'Prueba');` y recargar *Nueva solicitud* | El nuevo tipo aparece en el combobox |
| 2 | Registrar mantenimiento válido | Llenar el formulario y guardar | Mensaje de éxito y aparece en el listado |
| 3 | Datos inválidos / FK inexistente | Hora 22:00 o kilometraje -5; o con F12 cambiar el `value` de una opción del combo a `999` | No guarda y muestra el error |
| 4 | Editar | Botón ✏️ en el listado, cambiar datos y guardar | Carga datos y combos; persiste los cambios |
| 5 | Eliminar | Botón 🗑️ → *Sí, eliminar* → Aceptar | Desaparece del listado y de la BD |
| 6 | Reiniciar la aplicación | Detener y volver a ejecutar | Los registros siguen disponibles |

---

## Uso de IA y recursos externos

- [`Registro_Prompts_y_Fuentes_AD02_SilvaBrandon.docx`](Registro_Prompts_y_Fuentes_AD02_SilvaBrandon.docx) – registro de prompts, respuestas aprovechadas y fuentes verificadas.
- [`REGISTRO_IA.md`](REGISTRO_IA.md) – resumen del uso de IA y verificación.
