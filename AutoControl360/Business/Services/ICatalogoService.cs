using AutoControl360.Models;

namespace AutoControl360.Business.Services
{
    public interface ICatalogoService
    {
        List<Vehiculo> ObtenerVehiculos();
        List<TipoMantenimiento> ObtenerTiposMantenimiento();
    }
}
