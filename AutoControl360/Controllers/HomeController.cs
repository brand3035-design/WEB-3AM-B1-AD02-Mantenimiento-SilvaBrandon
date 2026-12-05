using System.Diagnostics;
using AutoControl360.Business.Services;
using AutoControl360.Models;
using AutoControl360.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AutoControl360.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMantenimientoService _mantenimientoService;
        private readonly ICatalogoService _catalogoService;

        public HomeController(IMantenimientoService mantenimientoService, ICatalogoService catalogoService)
        {
            _mantenimientoService = mantenimientoService;
            _catalogoService = catalogoService;
        }

        // GET: / -> Panel principal con resumen de mantenimientos
        public IActionResult Index()
        {
            List<Mantenimiento> lista = _mantenimientoService.Listar();

            var modelo = new InicioViewModel
            {
                Total = lista.Count,
                Pendientes = lista.Count(m => m.Estado == EstadosMantenimiento.Pendiente),
                EnProceso = lista.Count(m => m.Estado == EstadosMantenimiento.EnProceso),
                Finalizados = lista.Count(m => m.Estado == EstadosMantenimiento.Finalizado),
                Proximos = lista
                    .Where(m => m.Estado == EstadosMantenimiento.Pendiente || m.Estado == EstadosMantenimiento.EnProceso)
                    .OrderBy(m => m.Fecha).ThenBy(m => m.Hora)
                    .Take(5)
                    .ToList()
            };
            return View(modelo);
        }

        // GET: /Home/Catalogos -> Vehículos y tipos de mantenimiento registrados en la BD
        public IActionResult Catalogos()
        {
            var modelo = new CatalogosViewModel
            {
                Vehiculos = _catalogoService.ObtenerVehiculos(),
                TiposMantenimiento = _catalogoService.ObtenerTiposMantenimiento()
            };
            return View(modelo);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
