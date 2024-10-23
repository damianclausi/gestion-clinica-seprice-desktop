using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clínica_SePrice_CE.Entidades
{
    public class E_Turno
    {
        public int IdTurno { get; set; }
        public DateTime FechaHora { get; set; }
        public int IdPaciente { get; set; }
        public int IdProfesionalMedico { get; set; }
        public bool Confirmado { get; set; }
        public bool Cancelado { get; set; }

        // Relación con Paciente
        public E_Paciente Paciente { get; set; }

        // Relación con ProfesionalMedico
        public E_ProfesionalMedico ProfesionalMedico { get; set; }
    }

}
