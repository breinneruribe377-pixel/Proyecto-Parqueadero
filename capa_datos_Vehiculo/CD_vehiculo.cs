using System;
using System.Data;
using System.Data.SqlClient;
using capa_entidad_vehiculo;
using Capa_Datos;   

namespace capa_datos_Vehiculo
{
    public class CD_vehiculo
    {
        public DataTable Listar()
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("Listar_Vehiculos", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable tabla = new DataTable();
                da.Fill(tabla);
                return tabla;
            }
        }

        public void Insertar(Vehiculo v, out string mensaje)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("Mantenimiento_Vehiculo", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id_Vehiculo", DBNull.Value);
                cmd.Parameters.AddWithValue("@Id_Cliente", v.Id_Cliente);
                cmd.Parameters.AddWithValue("@Placa", v.Placa);
                cmd.Parameters.AddWithValue("@Marca", v.Marca);
                cmd.Parameters.AddWithValue("@Modelo", v.Modelo);
                cmd.Parameters.AddWithValue("@Color", v.Color);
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

        public void Actualizar(Vehiculo v, out string mensaje)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("Mantenimiento_Vehiculo", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id_Vehiculo", v.Id_Vehiculo);
                cmd.Parameters.AddWithValue("@Id_Cliente", v.Id_Cliente);
                cmd.Parameters.AddWithValue("@Placa", v.Placa);
                cmd.Parameters.AddWithValue("@Marca", v.Marca);
                cmd.Parameters.AddWithValue("@Modelo", v.Modelo);
                cmd.Parameters.AddWithValue("@Color", v.Color);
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

        public void Eliminar(Vehiculo v, out string mensaje)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("Mantenimiento_Vehiculo", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id_Vehiculo", v.Id_Vehiculo);
                cmd.Parameters.AddWithValue("@Id_Cliente", 0);
                cmd.Parameters.AddWithValue("@Placa", "");
                cmd.Parameters.AddWithValue("@Marca", "");
                cmd.Parameters.AddWithValue("@Modelo", "");
                cmd.Parameters.AddWithValue("@Color", "");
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
