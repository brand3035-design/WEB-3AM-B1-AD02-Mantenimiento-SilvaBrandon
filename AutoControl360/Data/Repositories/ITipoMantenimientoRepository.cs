using AutoControl360.Models;

namespace AutoControl360.Data.Repositories
{
    public interface ITipoMantenimientoRepository
    {
        List<TipoMantenimiento> ObtenerTodos();
        bool Existe(int id);
    }
}
