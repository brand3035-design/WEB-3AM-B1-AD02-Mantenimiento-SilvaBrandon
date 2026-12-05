using System.Data;
using AutoControl360.Models;
using Microsoft.Data.SqlClient;

namespace AutoControl360.Data.Repositories
{
    // Acceso a datos de la tabla TiposMantenimiento con ADO.NET
    public class TipoMantenimientoRepository : ITipoMantenimientoRepository
    {
        private readonly ConexionBD _conexion;

        public TipoMantenimientoRepository(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public List<TipoMantenimiento> ObtenerTodos()
        {
            var lista = new List<TipoMantenimiento>();
            const string sql = @"SELECT Id, Nombre, Descripcion
                                 FROM dbo.TiposMantenimiento
                                 ORDER BY Nombre";

            using SqlConnection cn = _conexion.CrearConexion();
            using var cmd = new SqlCommand(sql, cn);
            cn.Open();
            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                int colDescripcion = dr.GetOrdinal("Descripcion");
                lista.Add(new TipoMantenimiento
                {
                    Id = dr.GetInt32(dr.GetOrdinal("Id")),
                    Nombre = dr.GetString(dr.GetOrdinal("Nombre")),
                    Descripcion = dr.IsDBNull(colDescripcion) ? null : dr.GetString(colDescripcion)
                });
            }
            return lista;
        }

        public bool Existe(int id)
        {
            const string sql = "SELECT COUNT(1) FROM dbo.TiposMantenimiento WHERE Id = @Id";

            using SqlConnection cn = _conexion.CrearConexion();
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            cn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
    }
}
