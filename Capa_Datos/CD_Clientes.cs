using System;
using System.Data;
using System.Data.SqlClient;
using Capa_Entidad;


namespace Capa_Datos
{
    public class CD_Clientes
    {
        public DataTable Listar()
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("Listar_Clientes", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable tabla = new DataTable();
                da.Fill(tabla);
                return tabla;
            }
        }

        public void Insertar(Cliente c, out string mensaje)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("Mantenimiento_Clientes", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id_Cliente", DBNull.Value);
                cmd.Parameters.AddWithValue("@Nombre", c.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", c.Apellido);
                cmd.Parameters.AddWithValue("@Telefono", c.Telefono);
                cmd.Parameters.AddWithValue("@Correo", c.Correo);
                cmd.Parameters.AddWithValue("@Accion", "1");

                SqlParameter msg = new SqlParameter("@Mensaje", SqlDbType.NVarChar, 100)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(msg);

                cn.Open();
                cmd.ExecuteNonQuery();
                mensaje = msg.Value.ToString();
            }
        }

        public void Actualizar(Cliente c, out string mensaje)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("Mantenimiento_Clientes", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id_Cliente", c.Id_Cliente);
                cmd.Parameters.AddWithValue("@Nombre", c.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", c.Apellido);
                cmd.Parameters.AddWithValue("@Telefono", c.Telefono);
                cmd.Parameters.AddWithValue("@Correo", c.Correo);
                cmd.Parameters.AddWithValue("@Accion", "2");

                SqlParameter msg = new SqlParameter("@Mensaje", SqlDbType.NVarChar, 100)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(msg);

                cn.Open();
                cmd.ExecuteNonQuery();
                mensaje = msg.Value.ToString();
            }
        }

        public void Eliminar(Cliente c, out string mensaje)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("Mantenimiento_Clientes", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id_Cliente", c.Id_Cliente);
                cmd.Parameters.AddWithValue("@Nombre", "");
                cmd.Parameters.AddWithValue("@Apellido", "");
                cmd.Parameters.AddWithValue("@Telefono", "");
                cmd.Parameters.AddWithValue("@Correo", "");
                cmd.Parameters.AddWithValue("@Accion", "3");

                SqlParameter msg = new SqlParameter("@Mensaje", SqlDbType.NVarChar, 100)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(msg);

                cn.Open();
                cmd.ExecuteNonQuery();
                mensaje = msg.Value.ToString();
            }
        }
    }
}
