using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clínica_SePrice_CE.Entidades
{
    public class E_FranjaHoraria
    {
        public int IdFranjaHoraria { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public int IdAgenda { get; set; }

        // Relación con Agenda
        public E_Agenda Agenda { get; set; }
    }

}
