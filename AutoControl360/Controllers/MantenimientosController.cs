using AutoControl360.Business.Services;
using AutoControl360.Models;
using AutoControl360.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AutoControl360.Controllers
{
    // Capa de presentación: recibe las peticiones y llama a la capa de negocio
    public class MantenimientosController : Controller
    {
        private readonly IMantenimientoService _mantenimientoService;
        private readonly ICatalogoService _catalogoService;

        public MantenimientosController(IMantenimientoService mantenimientoService, ICatalogoService catalogoService)
        {
            _mantenimientoService = mantenimientoService;
            _catalogoService = catalogoService;
        }

        // GET: /Mantenimientos -> Listado
        public IActionResult Index()
        {
            List<Mantenimiento> lista = _mantenimientoService.Listar();
            return View(lista);
        }

        // GET: /Mantenimientos/Crear
        public IActionResult Crear()
        {
            var modelo = new MantenimientoFormViewModel
            {
                Fecha = DateTime.Today,
                Hora = new TimeSpan(8, 0, 0),
                Estado = EstadosMantenimiento.Pendiente
            };
            CargarCombos(modelo);
            return View(modelo);
        }

        // POST: /Mantenimientos/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(MantenimientoFormViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                CargarCombos(modelo);   // Repoblar los catálogos si hay errores
                return View(modelo);
            }

            ResultadoOperacion resultado = _mantenimientoService.Registrar(ConvertirAEntidad(modelo));

            if (!resultado.Exito)
            {
                AgregarErroresAlModelState(resultado);
                CargarCombos(modelo);
                return View(modelo);
            }

            TempData["Exito"] = resultado.Mensaje;
            return RedirectToAction(nameof(Index));
        }

        // GET: /Mantenimientos/Editar/5
        public IActionResult Editar(int id)
        {
            Mantenimiento? m = _mantenimientoService.ObtenerPorId(id);
            if (m == null)
            {
                TempData["Error"] = "El mantenimiento solicitado no existe.";
                return RedirectToAction(nameof(Index));
            }

            var modelo = new MantenimientoFormViewModel
            {
                Id = m.Id,
                IdVehiculo = m.IdVehiculo,
                IdTipoMantenimiento = m.IdTipoMantenimiento,
                Fecha = m.Fecha,
                Hora = m.Hora,
                Kilometraje = m.Kilometraje,
                Estado = m.Estado,
                Observaciones = m.Observaciones
            };
            CargarCombos(modelo);   // Los combos quedan con el valor actual seleccionado
            return View(modelo);
        }

        // POST: /Mantenimientos/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(int id, MantenimientoFormViewModel modelo)
        {
            if (id != modelo.Id)
            {
                TempData["Error"] = "La solicitud no es válida.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                CargarCombos(modelo);
                return View(modelo);
            }

            ResultadoOperacion resultado = _mantenimientoService.Actualizar(ConvertirAEntidad(modelo));

            if (!resultado.Exito)
            {
                AgregarErroresAlModelState(resultado);
                CargarCombos(modelo);
                return View(modelo);
            }

            TempData["Exito"] = resultado.Mensaje;
            return RedirectToAction(nameof(Index));
        }

        // POST: /Mantenimientos/CambiarEstado
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarEstado(int id, string estado)
        {
            ResultadoOperacion resultado = _mantenimientoService.CambiarEstado(id, estado);

            if (resultado.Exito)
                TempData["Exito"] = resultado.Mensaje;
            else
                TempData["Error"] = string.Join(" ", resultado.Errores.Values);

            return RedirectToAction(nameof(Index));
        }

        // GET: /Mantenimientos/Eliminar/5 -> Página de confirmación
        public IActionResult Eliminar(int id)
        {
            Mantenimiento? m = _mantenimientoService.ObtenerPorId(id);
            if (m == null)
            {
                TempData["Error"] = "El mantenimiento solicitado no existe.";
                return RedirectToAction(nameof(Index));
            }
            return View(m);
        }

        // POST: /Mantenimientos/Eliminar/5 -> Eliminación confirmada
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public IActionResult EliminarConfirmado(int id)
        {
            ResultadoOperacion resultado = _mantenimientoService.Eliminar(id);

            if (resultado.Exito)
                TempData["Exito"] = resultado.Mensaje;
            else
                TempData["Error"] = string.Join(" ", resultado.Errores.Values);

            return RedirectToAction(nameof(Index));
        }

        // ---------- Métodos de apoyo ----------

        // Carga los combobox desde la base de datos y marca el valor seleccionado
        private void CargarCombos(MantenimientoFormViewModel modelo)
        {
            modelo.Vehiculos = _catalogoService.ObtenerVehiculos()
                .Select(v => new SelectListItem
                {
                    Value = v.Id.ToString(),
                    Text = v.Descripcion,
                    Selected = v.Id == modelo.IdVehiculo
                })
                .ToList();

            modelo.TiposMantenimiento = _catalogoService.ObtenerTiposMantenimiento()
                .Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.Nombre,
                    Selected = t.Id == modelo.IdTipoMantenimiento
                })
                .ToList();
        }

        private static Mantenimiento ConvertirAEntidad(MantenimientoFormViewModel modelo)
        {
            return new Mantenimiento
            {
                Id = modelo.Id,
                IdVehiculo = modelo.IdVehiculo ?? 0,
                IdTipoMantenimiento = modelo.IdTipoMantenimiento ?? 0,
                Fecha = modelo.Fecha ?? DateTime.MinValue,
                Hora = modelo.Hora ?? TimeSpan.Zero,
                Kilometraje = modelo.Kilometraje ?? -1,
                Estado = modelo.Estado,
                Observaciones = modelo.Observaciones
            };
        }

        private void AgregarErroresAlModelState(ResultadoOperacion resultado)
        {
            foreach (var error in resultado.Errores)
            {
                ModelState.AddModelError(error.Key, error.Value);
            }
        }
    }
}
