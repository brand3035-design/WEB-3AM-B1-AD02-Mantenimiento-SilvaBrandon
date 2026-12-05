using AutoControl360.Data.Repositories;
using AutoControl360.Models;

namespace AutoControl360.Business.Services
{
    // Entrega los catálogos (vehículos y tipos) que llenan los combobox
    public class CatalogoService : ICatalogoService
    {
        private readonly IVehiculoRepository _vehiculoRepository;
        private readonly ITipoMantenimientoRepository _tipoRepository;

        public CatalogoService(IVehiculoRepository vehiculoRepository, ITipoMantenimientoRepository tipoRepository)
        {
            _vehiculoRepository = vehiculoRepository;
            _tipoRepository = tipoRepository;
        }

        public List<Vehiculo> ObtenerVehiculos() => _vehiculoRepository.ObtenerTodos();

        public List<TipoMantenimiento> ObtenerTiposMantenimiento() => _tipoRepository.ObtenerTodos();
    }
}
