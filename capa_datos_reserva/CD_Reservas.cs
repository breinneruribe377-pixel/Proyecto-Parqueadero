using System;
using System.Data;
using System.Data.SqlClient;
using capa_entidad_reserva;
using Capa_Datos; 

namespace capa_datos_reserva
{
    public class CD_Reservas
    {
        public DataTable Listar()
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("Listar_Reservas", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void Insertar(Reserva r, out string mensaje)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("Mantenimiento_Reservas", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id_Reserva", DBNull.Value);
                cmd.Parameters.AddWithValue("@Id_Vehiculo", r.Id_Vehiculo);
                cmd.Parameters.AddWithValue("@Id_Espacio", r.Id_Espacio);
                cmd.Parameters.AddWithValue("@Fecha_Entrada", r.Fecha_Entrada);
                cmd.Parameters.AddWithValue("@Fecha_Salida", (object)r.Fecha_Salida ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Costo", r.Costo);
                cmd.Parameters.AddWithValue("@Accion", "1");

                SqlParameter pMensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, 100)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(pMensaje);

                cn.Open();
                cmd.ExecuteNonQuery();
                mensaje = pMensaje.Value.ToString();
            }
        }

        public void Actualizar(Reserva r, out string mensaje)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("Mantenimiento_Reservas", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id_Reserva", r.Id_Reserva);
                cmd.Parameters.AddWithValue("@Id_Vehiculo", r.Id_Vehiculo);
                cmd.Parameters.AddWithValue("@Id_Espacio", r.Id_Espacio);
                cmd.Parameters.AddWithValue("@Fecha_Entrada", r.Fecha_Entrada);
                cmd.Parameters.AddWithValue("@Fecha_Salida", (object)r.Fecha_Salida ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Costo", r.Costo);
                cmd.Parameters.AddWithValue("@Accion", "2");

                SqlParameter pMensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, 100)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(pMensaje);

                cn.Open();
                cmd.ExecuteNonQuery();
                mensaje = pMensaje.Value.ToString();
            }
        }

        public void Eliminar(Reserva r, out string mensaje)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("Mantenimiento_Reservas", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id_Reserva", r.Id_Reserva);
                cmd.Parameters.AddWithValue("@Id_Vehiculo", DBNull.Value);
                cmd.Parameters.AddWithValue("@Id_Espacio", DBNull.Value);
                cmd.Parameters.AddWithValue("@Fecha_Entrada", DBNull.Value);
                cmd.Parameters.AddWithValue("@Fecha_Salida", DBNull.Value);
                cmd.Parameters.AddWithValue("@Costo", DBNull.Value);
                cmd.Parameters.AddWithValue("@Accion", "3");

                SqlParameter pMensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, 100)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(pMensaje);

                cn.Open();
                cmd.ExecuteNonQuery();
                mensaje = pMensaje.Value.ToString();
            }
        }

        public DataTable MostrarReservas()
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                string query = @"
                    SELECT 
                        r.Id_Reserva,
                        r.Id_Vehiculo,
                        v.Placa,
                        c.Nombre,
                        c.Apellido,
                        r.Id_Espacio,
                        e.Codigo AS Espacio,
                        r.Fecha_Entrada,
                        r.Fecha_Salida,
                        r.Costo
                    FROM Reservas r
                    INNER JOIN Vehiculos v ON r.Id_Vehiculo = v.Id_Vehiculo
                    INNER JOIN Clientes c ON v.Id_Cliente = c.Id_Cliente
                    INNER JOIN Espacios e ON r.Id_Espacio = e.Id_Espacio";

                SqlDataAdapter da = new SqlDataAdapter(query, cn);
                da.Fill(tabla);
            }

            return tabla;
        }
    }

    public class CD_Tarifas
    {
        public decimal ObtenerTarifaPorTipo(string tipoVehiculo)
        {
            decimal tarifa = 0;

            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SELECT CostoPorHora FROM Tarifas WHERE TipoVehiculo = @tipo", cn);
                cmd.Parameters.AddWithValue("@tipo", tipoVehiculo);

                cn.Open();
                object result = cmd.ExecuteScalar();

                if (result != null)
                    tarifa = Convert.ToDecimal(result);
            }

            return tarifa;
        }
    }
}
