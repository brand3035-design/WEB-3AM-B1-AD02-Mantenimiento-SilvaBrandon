using System.Data;
using AutoControl360.Models;
using Microsoft.Data.SqlClient;

namespace AutoControl360.Data.Repositories
{
    // Acceso a datos de la tabla Vehiculos con ADO.NET
    public class VehiculoRepository : IVehiculoRepository
    {
        private readonly ConexionBD _conexion;

        public VehiculoRepository(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public List<Vehiculo> ObtenerTodos()
        {
            var lista = new List<Vehiculo>();
            const string sql = @"SELECT Id, Placa, Marca, Modelo, Anio, Kilometraje
                                 FROM dbo.Vehiculos
                                 ORDER BY Placa";

            using SqlConnection cn = _conexion.CrearConexion();
            using var cmd = new SqlCommand(sql, cn);
            cn.Open();
            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Vehiculo
                {
                    Id = dr.GetInt32(dr.GetOrdinal("Id")),
                    Placa = dr.GetString(dr.GetOrdinal("Placa")),
                    Marca = dr.GetString(dr.GetOrdinal("Marca")),
                    Modelo = dr.GetString(dr.GetOrdinal("Modelo")),
                    Anio = dr.GetInt32(dr.GetOrdinal("Anio")),
                    Kilometraje = dr.GetInt32(dr.GetOrdinal("Kilometraje"))
                });
            }
            return lista;
        }

        public bool Existe(int id)
        {
            const string sql = "SELECT COUNT(1) FROM dbo.Vehiculos WHERE Id = @Id";

            using SqlConnection cn = _conexion.CrearConexion();
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            cn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
    }
}
