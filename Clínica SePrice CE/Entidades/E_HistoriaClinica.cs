using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clínica_SePrice_CE.Entidades
{

    public class E_HistoriaClinica
    {
        public int IdHistoriaClinica { get; set; }
        public string Notas { get; set; }
        public int IdPaciente { get; set; }

        // Relación con Paciente
        public E_Paciente Paciente { get; set; }
    }

}
