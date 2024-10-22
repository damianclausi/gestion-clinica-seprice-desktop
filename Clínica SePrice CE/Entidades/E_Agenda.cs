using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clínica_SePrice_CE.Entidades
{
    public class E_Agenda
    {
        public int IdAgenda { get; set; }
        public DateTime Fecha { get; set; }
        public bool SobreturnosPermitidos { get; set; }
        public int IdProfesionalMedico { get; set; }

        // Relación con ProfesionalMedico
        public E_ProfesionalMedico ProfesionalMedico { get; set; }
    }

}
