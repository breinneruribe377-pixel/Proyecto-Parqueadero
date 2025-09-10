using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Capa_Entidad;
using Capa_Datos;


namespace Capa_Negocio
{
    public class CN_Clientes
    {
        private CD_Clientes cd = new CD_Clientes();

        public DataTable MostrarClientes()
        {
            return cd.Listar();
        }

        public void AgregarCliente(Cliente cliente, out string mensaje)
        {
            cd.Insertar(cliente, out mensaje);
        }

        public void ActualizarCliente(Cliente cliente, out string mensaje)
        {
            cd.Actualizar(cliente, out mensaje);
        }

        public void EliminarCliente(Cliente cliente, out string mensaje)
        {
            cd.Eliminar(cliente, out mensaje);
        }
    }
}
