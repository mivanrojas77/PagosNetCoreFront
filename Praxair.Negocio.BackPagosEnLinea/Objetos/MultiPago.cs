using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praxair.Negocio.BackPagosEnLinea.Objetos
{
    public class MultiPago
    {
        public int Id { get; set; }
        public string Referencia { get; set; }
        public double Valor { get; set; }
        public DateTime FechaPago { get; set; }


    }
}
