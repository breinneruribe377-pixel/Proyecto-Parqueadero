using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using capa_entidad_espacio;

namespace capa_datos_espacio
{
    public class CD_Espacios
    {
        private string cadena = ConfigurationManager.ConnectionStrings["conexionSQL"].ConnectionString;

        public DataTable Listar()
        {
            using (SqlConnection cn = new SqlConnection(cadena))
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
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("Mantenimiento_Espacios", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id_Espacio", DBNull.Value);
                cmd.Parameters.AddWithValue("@Codigo", e.Codigo);
                cmd.Parameters.AddWithValue("@Tipo", e.Tipo);
                cmd.Parameters.AddWithValue("@Estado", e.Estado);
                cmd.Parameters.AddWithValue("@Accion", '1');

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
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("Mantenimiento_Espacios", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id_Espacio", e.Id_Espacio);
                cmd.Parameters.AddWithValue("@Codigo", e.Codigo);
                cmd.Parameters.AddWithValue("@Tipo", e.Tipo);
                cmd.Parameters.AddWithValue("@Estado", e.Estado);
                cmd.Parameters.AddWithValue("@Accion", '2');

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
            string cadena = ConfigurationManager.ConnectionStrings["conexionSQL"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                try
                {
                    cn.Open();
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
            string conexion = ConfigurationManager.ConnectionStrings["conexionSQL"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(conexion))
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
            string cadena = ConfigurationManager.ConnectionStrings["conexionSQL"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(cadena))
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
                catch (Exception)
                {
                    // Quita MessageBox si estás en una clase de datos
                    tipo = ""; // o maneja el error con logs si es necesario
                }
            }

            return tipo;
        }
        public DataTable MostrarEspaciosDisponibles()
        {
            DataTable tabla = new DataTable();
            string cadena = ConfigurationManager.ConnectionStrings["conexionSQL"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(cadena))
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
            string cadena = ConfigurationManager.ConnectionStrings["conexionSQL"].ConnectionString;

            using (SqlConnection cn = new SqlConnection(cadena))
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
                catch (Exception)
                {
                    // Puedes registrar el error si quieres
                    estado = "";
                }
            }

            return estado;
        }


    }
}

