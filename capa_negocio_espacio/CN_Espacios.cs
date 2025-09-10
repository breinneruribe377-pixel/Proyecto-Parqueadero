using System;
using System.Data;
using capa_entidad_espacio;
using capa_datos_espacio;

namespace capa_negocio_espacio
{
    public class CN_Espacios
    {
        private CD_Espacios cd = new CD_Espacios();

        public DataTable MostrarEspacios()
        {
            return cd.Listar();
        }

        public void AgregarEspacio(espacio espacio, out string mensaje)
        {
            cd.Insertar(espacio, out mensaje);
        }

        public void ActualizarEspacio(espacio espacio, out string mensaje)
        {
            cd.Actualizar(espacio, out mensaje);
        }

        public void EliminarEspacio(espacio espacio, out string mensaje)
        {
            mensaje = "";
            cd.Eliminar(espacio, ref mensaje);
        }

        public void CambiarEstadoEspacio(int idEspacio, string nuevoEstado)
        {
            CD_Espacios datos = new CD_Espacios();
            datos.ActualizarEstado(idEspacio, nuevoEstado);
        }

        public string ObtenerTipoEspacio(int idEspacio)
        {
            CD_Espacios datos = new CD_Espacios();
            return datos.ObtenerTipoPorId(idEspacio);
        }

        public DataTable MostrarEspaciosDisponibles()
        {
            CD_Espacios datos = new CD_Espacios();
            return datos.MostrarEspaciosDisponibles();
        }

        public string ObtenerEstadoEspacio(int idEspacio)
        {
            CD_Espacios datos = new CD_Espacios();
            return datos.ObtenerEstadoEspacio(idEspacio);
        }
    }
}
