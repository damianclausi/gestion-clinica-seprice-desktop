using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clínica_SePrice_CE.Entidades
{
    public class E_ProfesionalMedico
    {
        public int IdProfesionalMedico { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Matricula { get; set; }
        public decimal TarifaPorConsulta { get; set; }
        public int IdEspecialidad { get; set; }

        // Relación con Especialidad
        public E_Especialidad Especialidad { get; set; }
    }

}
