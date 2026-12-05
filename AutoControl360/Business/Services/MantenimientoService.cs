using AutoControl360.Data.Repositories;
using AutoControl360.Models;
using Microsoft.Data.SqlClient;

namespace AutoControl360.Business.Services
{
    // Capa de negocio: valida los datos y coordina las operaciones de los repositorios
    public class MantenimientoService : IMantenimientoService
    {
        // Reglas de negocio del taller
        private const int KilometrajeMaximo = 2_000_000;
        private static readonly DateTime FechaMinima = new(2000, 1, 1);
        private static readonly TimeSpan HoraApertura = new(7, 0, 0);   // 07:00
        private static readonly TimeSpan HoraCierre = new(19, 0, 0);    // 19:00

        private readonly IMantenimientoRepository _mantenimientoRepository;
        private readonly IVehiculoRepository _vehiculoRepository;
        private readonly ITipoMantenimientoRepository _tipoRepository;

        public MantenimientoService(IMantenimientoRepository mantenimientoRepository,
                                    IVehiculoRepository vehiculoRepository,
                                    ITipoMantenimientoRepository tipoRepository)
        {
            _mantenimientoRepository = mantenimientoRepository;
            _vehiculoRepository = vehiculoRepository;
            _tipoRepository = tipoRepository;
        }

        public List<Mantenimiento> Listar() => _mantenimientoRepository.ObtenerTodos();

        public Mantenimiento? ObtenerPorId(int id)
        {
            if (id <= 0) return null;
            return _mantenimientoRepository.ObtenerPorId(id);
        }

        public ResultadoOperacion Registrar(Mantenimiento mantenimiento)
        {
            var resultado = Validar(mantenimiento);
            if (!resultado.Exito) return resultado;

            try
            {
                mantenimiento.Id = _mantenimientoRepository.Insertar(mantenimiento);
                resultado.Mensaje = "Mantenimiento registrado correctamente.";
            }
            catch (SqlException ex)
            {
                resultado.AgregarError("", TraducirErrorSql(ex));
            }
            return resultado;
        }

        public ResultadoOperacion Actualizar(Mantenimiento mantenimiento)
        {
            var resultado = new ResultadoOperacion();

            if (_mantenimientoRepository.ObtenerPorId(mantenimiento.Id) == null)
            {
                resultado.AgregarError("", "El mantenimiento que intenta editar no existe.");
                return resultado;
            }

            resultado = Validar(mantenimiento);
            if (!resultado.Exito) return resultado;

            try
            {
                _mantenimientoRepository.Actualizar(mantenimiento);
                resultado.Mensaje = "Mantenimiento actualizado correctamente.";
            }
            catch (SqlException ex)
            {
                resultado.AgregarError("", TraducirErrorSql(ex));
            }
            return resultado;
        }

        public ResultadoOperacion CambiarEstado(int id, string estado)
        {
            var resultado = new ResultadoOperacion();

            if (!EstadosMantenimiento.Lista.Contains(estado))
            {
                resultado.AgregarError("", "El estado seleccionado no es válido.");
                return resultado;
            }

            if (!_mantenimientoRepository.CambiarEstado(id, estado))
            {
                resultado.AgregarError("", "No se encontró el mantenimiento.");
                return resultado;
            }

            resultado.Mensaje = $"Estado cambiado a \"{estado}\".";
            return resultado;
        }

        public ResultadoOperacion Eliminar(int id)
        {
            var resultado = new ResultadoOperacion();

            if (!_mantenimientoRepository.Eliminar(id))
            {
                resultado.AgregarError("", "No se encontró el mantenimiento a eliminar.");
                return resultado;
            }

            resultado.Mensaje = "Mantenimiento eliminado correctamente.";
            return resultado;
        }

        // ---------- Validaciones del lado del servidor ----------

        private ResultadoOperacion Validar(Mantenimiento m)
        {
            var r = new ResultadoOperacion();

            // Claves foráneas: deben existir en la base de datos
            if (m.IdVehiculo <= 0 || !_vehiculoRepository.Existe(m.IdVehiculo))
                r.AgregarError(nameof(m.IdVehiculo), "El vehículo seleccionado no existe.");

            if (m.IdTipoMantenimiento <= 0 || !_tipoRepository.Existe(m.IdTipoMantenimiento))
                r.AgregarError(nameof(m.IdTipoMantenimiento), "El tipo de mantenimiento seleccionado no existe.");

            // Fecha: dentro de un rango razonable
            DateTime fechaMaxima = DateTime.Today.AddYears(1);
            if (m.Fecha.Date < FechaMinima || m.Fecha.Date > fechaMaxima)
                r.AgregarError(nameof(m.Fecha),
                    $"La fecha debe estar entre {FechaMinima:dd/MM/yyyy} y {fechaMaxima:dd/MM/yyyy}.");

            // Hora: dentro del horario de atención del taller
            if (m.Hora < HoraApertura || m.Hora > HoraCierre)
                r.AgregarError(nameof(m.Hora),
                    $"La hora debe estar dentro del horario del taller ({HoraApertura:hh\\:mm} a {HoraCierre:hh\\:mm}).");

            // Kilometraje: no negativo
            if (m.Kilometraje < 0)
                r.AgregarError(nameof(m.Kilometraje), "El kilometraje no puede ser negativo.");
            else if (m.Kilometraje > KilometrajeMaximo)
                r.AgregarError(nameof(m.Kilometraje), "El kilometraje ingresado no es válido.");

            // Estado: solo valores permitidos
            if (!EstadosMantenimiento.Lista.Contains(m.Estado))
                r.AgregarError(nameof(m.Estado), "El estado seleccionado no es válido.");

            // Observaciones: longitud máxima
            if (!string.IsNullOrEmpty(m.Observaciones) && m.Observaciones.Trim().Length > 500)
                r.AgregarError(nameof(m.Observaciones), "Las observaciones no pueden superar los 500 caracteres.");

            return r;
        }

        private static string TraducirErrorSql(SqlException ex)
        {
            return ex.Number switch
            {
                547 => "No se pudo guardar: el vehículo o el tipo de mantenimiento no existe en la base de datos.",
                2627 or 2601 => "Ya existe un registro con esos datos.",
                _ => "Ocurrió un error en la base de datos. Intente nuevamente."
            };
        }
    }
}
