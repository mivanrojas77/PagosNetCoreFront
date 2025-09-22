using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praxair.Negocio.BackPagosEnLinea.Objetos
{
    public class Pago
    {
        public int Id { get; set; }
        public int IdSesion { get; set; }
        public string Documento { get; set; }
        public int Empresa { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public double MontoDocumento { get; set; }
        public int Estado { get; set; }
        public string ReportePago { get; set; }
        public DateTime FechaDocumento { get; set;}



    }
}
