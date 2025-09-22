using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praxair.Negocio.BackPagosEnLinea.Objetos
{
    public class PagoGeneral
    {
        public int EmpId { get; set; }
        public string Documento { get; set; }
        public double Monto { get; set; }
        public double Porcentaje { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public string Empresa { get; set; }

    }
}
