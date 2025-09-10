using System;
using System.Data;
using System.Data.SqlClient;
using capa_entidad_espacio;
using Capa_Datos;   

namespace capa_datos_espacio
{
    public class CD_Espacios
    {
        public DataTable Listar()
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("Listar_Espacios", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable tabla = new DataTable();
                da.Fill(tabla);
                return tabla;
            }
        }

        public void Insertar(espacio e, out string mensaje)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("Mantenimiento_Espacios", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id_Espacio", DBNull.Value);
                cmd.Parameters.AddWithValue("@Codigo", e.Codigo);
                cmd.Parameters.AddWithValue("@Tipo", e.Tipo);
                cmd.Parameters.AddWithValue("@Estado", e.Estado);
                cmd.Parameters.AddWithValue("@Accion", "1");

                SqlParameter pMensaje = new SqlParameter("@Mensaje", SqlDbType.VarChar, 100)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(pMensaje);

                cn.Open();
                cmd.ExecuteNonQuery();
                mensaje = pMensaje.Value.ToString();
            }
        }

        public void Actualizar(espacio e, out string mensaje)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("Mantenimiento_Espacios", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id_Espacio", e.Id_Espacio);
                cmd.Parameters.AddWithValue("@Codigo", e.Codigo);
                cmd.Parameters.AddWithValue("@Tipo", e.Tipo);
                cmd.Parameters.AddWithValue("@Estado", e.Estado);
                cmd.Parameters.AddWithValue("@Accion", "2");

                SqlParameter pMensaje = new SqlParameter("@Mensaje", SqlDbType.VarChar, 100)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(pMensaje);

                cn.Open();
                cmd.ExecuteNonQuery();
                mensaje = pMensaje.Value.ToString();
            }
        }

        public void Eliminar(espacio e, ref string mensaje)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Mantenimiento_Espacios", cn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Id_Espacio", e.Id_Espacio);
                    cmd.Parameters.AddWithValue("@Codigo", e.Codigo);
                    cmd.Parameters.AddWithValue("@Tipo", e.Tipo);
                    cmd.Parameters.AddWithValue("@Estado", e.Estado);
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
                catch (Exception ex)
                {
                    mensaje = "Error al eliminar: " + ex.Message;
                }
            }
        }

        public void ActualizarEstado(int idEspacio, string nuevoEstado)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                string query = "UPDATE Espacios SET Estado = @Estado WHERE Id_Espacio = @Id";
                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@Estado", nuevoEstado);
                cmd.Parameters.AddWithValue("@Id", idEspacio);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public string ObtenerTipoPorId(int idEspacio)
        {
            string tipo = "";

            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                string query = "SELECT Tipo FROM Espacios WHERE Id_Espacio = @Id";
                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@Id", idEspacio);

                try
                {
                    cn.Open();
                    object resultado = cmd.ExecuteScalar();
                    if (resultado != null)
                        tipo = resultado.ToString();
                }
                catch
                {
                    tipo = "";
                }
            }
            return tipo;
        }

        public DataTable MostrarEspaciosDisponibles()
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                string query = "SELECT Id_Espacio, Codigo FROM Espacios WHERE Estado = 'Disponible'";
                SqlDataAdapter da = new SqlDataAdapter(query, cn);
                da.Fill(tabla);
            }
            return tabla;
        }

        public string ObtenerEstadoEspacio(int idEspacio)
        {
            string estado = "";

            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                string query = "SELECT Estado FROM Espacios WHERE Id_Espacio = @Id";
                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@Id", idEspacio);

                try
                {
                    cn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                        estado = result.ToString();
                }
                catch
                {
                    estado = "";
                }
            }
            return estado;
        }
    }
}
