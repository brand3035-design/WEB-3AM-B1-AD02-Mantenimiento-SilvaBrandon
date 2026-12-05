using AutoControl360.Models;

namespace AutoControl360.Data.Repositories
{
    public interface IVehiculoRepository
    {
        List<Vehiculo> ObtenerTodos();
        bool Existe(int id);
    }
}
