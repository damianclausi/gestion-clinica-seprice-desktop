using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clínica_SePrice_CE.Entidades
{
    public class E_Pago
    {
        public int IdPago { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaPago { get; set; }
        public string MetodoPago { get; set; } // Efectivo, Tarjeta, etc.
        public int IdPaciente { get; set; }
        public int IdTurno { get; set; }

        // Relación con Paciente
        public E_Paciente Paciente { get; set; }

        // Relación con Turno
        public E_Turno Turno { get; set; }
    }

}
