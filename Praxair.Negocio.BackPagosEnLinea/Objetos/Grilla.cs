using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praxair.Negocio.BackPagosEnLinea.Objetos
{
    public class Grilla
    {
        public int EmpId { get; set; }
        public string Documento { get; set; }
        public string Monto { get; set; }
        public string Porcentaje { get; set; }
        public bool check { get; set; }
    }
}
