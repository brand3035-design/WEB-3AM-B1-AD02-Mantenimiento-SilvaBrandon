using System.Data;
using AutoControl360.Models;
using Microsoft.Data.SqlClient;

namespace AutoControl360.Data.Repositories
{
    // Operaciones CRUD de la tabla Mantenimientos con ADO.NET y consultas parametrizadas
    public class MantenimientoRepository : IMantenimientoRepository
    {
        private readonly ConexionBD _conexion;

        // Consulta base con INNER JOIN para traer la placa y el nombre del tipo
        private const string SelectBase = @"
            SELECT m.Id, m.IdVehiculo, m.IdTipoMantenimiento, m.Fecha, m.Hora,
                   m.Kilometraje, m.Estado, m.Observaciones,
                   v.Placa, v.Marca, v.Modelo,
                   t.Nombre AS TipoMantenimiento
            FROM dbo.Mantenimientos m
            INNER JOIN dbo.Vehiculos v          ON v.Id = m.IdVehiculo
            INNER JOIN dbo.TiposMantenimiento t ON t.Id = m.IdTipoMantenimiento";

        public MantenimientoRepository(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public List<Mantenimiento> ObtenerTodos()
        {
            var lista = new List<Mantenimiento>();
            string sql = SelectBase + " ORDER BY m.Fecha DESC, m.Hora DESC";

            using SqlConnection cn = _conexion.CrearConexion();
            using var cmd = new SqlCommand(sql, cn);
            cn.Open();
            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(Mapear(dr));
            }
            return lista;
        }

        public Mantenimiento? ObtenerPorId(int id)
        {
            string sql = SelectBase + " WHERE m.Id = @Id";

            using SqlConnection cn = _conexion.CrearConexion();
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            cn.Open();
            using SqlDataReader dr = cmd.ExecuteReader();
            return dr.Read() ? Mapear(dr) : null;
        }

        public int Insertar(Mantenimiento m)
        {
            const string sql = @"
                INSERT INTO dbo.Mantenimientos
                    (IdVehiculo, IdTipoMantenimiento, Fecha, Hora, Kilometraje, Estado, Observaciones)
                VALUES
                    (@IdVehiculo, @IdTipoMantenimiento, @Fecha, @Hora, @Kilometraje, @Estado, @Observaciones);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlConnection cn = _conexion.CrearConexion();
            using var cmd = new SqlCommand(sql, cn);
            AgregarParametros(cmd, m);
            cn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Actualizar(Mantenimiento m)
        {
            const string sql = @"
                UPDATE dbo.Mantenimientos
                SET IdVehiculo = @IdVehiculo,
                    IdTipoMantenimiento = @IdTipoMantenimiento,
                    Fecha = @Fecha,
                    Hora = @Hora,
                    Kilometraje = @Kilometraje,
                    Estado = @Estado,
                    Observaciones = @Observaciones
                WHERE Id = @Id";

            using SqlConnection cn = _conexion.CrearConexion();
            using var cmd = new SqlCommand(sql, cn);
            AgregarParametros(cmd, m);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = m.Id;
            cn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool CambiarEstado(int id, string estado)
        {
            const string sql = "UPDATE dbo.Mantenimientos SET Estado = @Estado WHERE Id = @Id";

            using SqlConnection cn = _conexion.CrearConexion();
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 20).Value = estado;
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            cn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(int id)
        {
            const string sql = "DELETE FROM dbo.Mantenimientos WHERE Id = @Id";

            using SqlConnection cn = _conexion.CrearConexion();
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            cn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        // ---------- Métodos de apoyo ----------

        private static void AgregarParametros(SqlCommand cmd, Mantenimiento m)
        {
            cmd.Parameters.Add("@IdVehiculo", SqlDbType.Int).Value = m.IdVehiculo;
            cmd.Parameters.Add("@IdTipoMantenimiento", SqlDbType.Int).Value = m.IdTipoMantenimiento;
            cmd.Parameters.Add("@Fecha", SqlDbType.Date).Value = m.Fecha.Date;
            cmd.Parameters.Add("@Hora", SqlDbType.Time).Value = m.Hora;
            cmd.Parameters.Add("@Kilometraje", SqlDbType.Int).Value = m.Kilometraje;
            cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 20).Value = m.Estado;
            cmd.Parameters.Add("@Observaciones", SqlDbType.VarChar, 500).Value =
                string.IsNullOrWhiteSpace(m.Observaciones) ? DBNull.Value : m.Observaciones.Trim();
        }

        private static Mantenimiento Mapear(SqlDataReader dr)
        {
            int colObs = dr.GetOrdinal("Observaciones");
            string placa = dr.GetString(dr.GetOrdinal("Placa"));

            return new Mantenimiento
            {
                Id = dr.GetInt32(dr.GetOrdinal("Id")),
                IdVehiculo = dr.GetInt32(dr.GetOrdinal("IdVehiculo")),
                IdTipoMantenimiento = dr.GetInt32(dr.GetOrdinal("IdTipoMantenimiento")),
                Fecha = dr.GetDateTime(dr.GetOrdinal("Fecha")),
                Hora = dr.GetTimeSpan(dr.GetOrdinal("Hora")),
                Kilometraje = dr.GetInt32(dr.GetOrdinal("Kilometraje")),
                Estado = dr.GetString(dr.GetOrdinal("Estado")),
                Observaciones = dr.IsDBNull(colObs) ? null : dr.GetString(colObs),
                Placa = placa,
                Vehiculo = $"{dr.GetString(dr.GetOrdinal("Marca"))} {dr.GetString(dr.GetOrdinal("Modelo"))}",
                TipoMantenimiento = dr.GetString(dr.GetOrdinal("TipoMantenimiento"))
            };
        }
    }
}
