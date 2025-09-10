using System.Configuration;
using System.Data.SqlClient;

namespace Capa_Datos
{
    public static class Conexion
    {
        private static readonly string cadena =
            ConfigurationManager.ConnectionStrings["ConexionSQL"].ConnectionString;

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadena);
        }
    }
}
