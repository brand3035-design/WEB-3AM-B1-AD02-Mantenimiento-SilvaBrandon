using AutoControl360.Models;

namespace AutoControl360.Business.Services
{
    public interface IMantenimientoService
    {
        List<Mantenimiento> Listar();
        Mantenimiento? ObtenerPorId(int id);
        ResultadoOperacion Registrar(Mantenimiento mantenimiento);
        ResultadoOperacion Actualizar(Mantenimiento mantenimiento);
        ResultadoOperacion CambiarEstado(int id, string estado);
        ResultadoOperacion Eliminar(int id);
    }
}
