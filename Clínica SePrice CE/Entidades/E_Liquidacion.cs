using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clínica_SePrice_CE.Entidades
{
    public class E_Liquidacion
    {
        public int IdLiquidacion { get; set; }
        public decimal MontoTotal { get; set; }
        public DateTime FechaLiquidacion { get; set; }
        public int IdProfesionalMedico { get; set; }

        // Relación con ProfesionalMedico
        public E_ProfesionalMedico ProfesionalMedico { get; set; }

        // Lista de Pagos relacionados a la liquidación
        public List<E_Pago> Pagos { get; set; }
    }

}
