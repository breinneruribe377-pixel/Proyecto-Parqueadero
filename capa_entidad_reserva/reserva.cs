using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace capa_entidad_reserva
{
    public class Reserva
    {
        public int Id_Reserva { get; set; }
        public int Id_Vehiculo { get; set; }
        public int Id_Espacio { get; set; }
        public DateTime Fecha_Entrada { get; set; }
        public DateTime Fecha_Salida { get; set; }
        public decimal Costo { get; set; }

    }
}
