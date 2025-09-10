using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using capa_datos_reserva;
using capa_entidad_reserva;
using System.Data;
using capa_datos_Vehiculo;
using capa_datos_espacio;


namespace capa_negocio_reserva
{
    public class CN_Reservas
    {
        private CD_Reservas cd = new CD_Reservas();
        private CD_vehiculo cdVehiculo = new CD_vehiculo();
        private CD_Espacios cdEspacio = new CD_Espacios();

        private CD_Reservas datos = new CD_Reservas();

        public DataTable MostrarReservas()
        {
            return datos.MostrarReservas();
        }

        public void AgregarReserva(Reserva r, out string mensaje)
        {
            datos.Insertar(r, out mensaje);
        }

        public void ActualizarReserva(Reserva r, out string mensaje)
        {
            datos.Actualizar(r, out mensaje);
        }

        public void EliminarReserva(Reserva r, out string mensaje)
        {
            datos.Eliminar(r, out mensaje);
        }

        public bool VehiculoYaReservado(int idVehiculo)
        {
            DataTable reservas = MostrarReservas();
            foreach (DataRow fila in reservas.Rows)
            {
                if (Convert.ToInt32(fila["Id_Vehiculo"]) == idVehiculo)
                    return true;
            }
            return false;
        }

    }




    public class CN_Tarifas
    {
        private CD_Tarifas datos = new CD_Tarifas();

        public decimal ObtenerTarifa(string tipoVehiculo)
        {
            return datos.ObtenerTarifaPorTipo(tipoVehiculo);
        }
    }
}
