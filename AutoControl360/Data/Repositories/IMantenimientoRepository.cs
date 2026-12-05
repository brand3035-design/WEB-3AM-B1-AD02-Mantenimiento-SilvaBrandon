using AutoControl360.Models;

namespace AutoControl360.Data.Repositories
{
    public interface IMantenimientoRepository
    {
        List<Mantenimiento> ObtenerTodos();
        Mantenimiento? ObtenerPorId(int id);
        int Insertar(Mantenimiento mantenimiento);
        bool Actualizar(Mantenimiento mantenimiento);
        bool CambiarEstado(int id, string estado);
        bool Eliminar(int id);
    }
}
