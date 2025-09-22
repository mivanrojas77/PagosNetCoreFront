using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praxair.Negocio.BackPagosEnLinea.Objetos
{
    public class CargoPago
    {
        public int Id { get; set; }
        public string Tipo { get; set; }
        public float ComisionV { get; set; }
        public float ComisionP { get; set; }

    }
}
