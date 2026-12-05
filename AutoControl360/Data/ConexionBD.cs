using Microsoft.Data.SqlClient;

namespace AutoControl360.Data
{
    // Lee la cadena de conexión de appsettings.json y crea conexiones a SQL Server
    public class ConexionBD
    {
        private readonly string _cadena;

        public ConexionBD(IConfiguration configuration)
        {
            _cadena = configuration.GetConnectionString("ConexionSQL")
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'ConexionSQL' en appsettings.json.");
        }

        public SqlConnection CrearConexion()
        {
            return new SqlConnection(_cadena);
        }
    }
}
