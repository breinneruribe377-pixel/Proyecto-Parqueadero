using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using capa_datos_Vehiculo;
using capa_entidad_vehiculo;


namespace capa_Negocio_vehiculo
{
    public class CN_Vehiculos
    {
        private CD_vehiculo cd = new CD_vehiculo();

        public DataTable MostrarVehiculos()
        {
            return cd.Listar();
        }

        public void AgregarVehiculo(Vehiculo vehiculo, out string mensaje)
        {
            cd.Insertar(vehiculo, out mensaje);
        }

        public void ActualizarVehiculo(Vehiculo vehiculo, out string mensaje)
        {
            cd.Actualizar(vehiculo, out mensaje);
        }

        public void EliminarVehiculo(Vehiculo vehiculo, out string mensaje)
        {
            cd.Eliminar(vehiculo, out mensaje);
        }

      

    }
}
