using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praxair.Negocio.BackPagosEnLinea.Objetos
{
    public class PagoDetalle
    {
        public int Id { get; set; }
        public int IdPago { get; set; }
        public DateTime FechaPago { get; set; }
        public double Monto { get; set; }
        public int EmpId { get; set; }
        public string Referencia { get; set; }

    }
}
