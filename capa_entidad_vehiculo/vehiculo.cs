using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace capa_entidad_vehiculo
{
    public class Vehiculo
    {
        public int Id_Vehiculo { get; set; }
        public int Id_Cliente { get; set; }
        public string Placa { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Color { get; set; }
    }
}
