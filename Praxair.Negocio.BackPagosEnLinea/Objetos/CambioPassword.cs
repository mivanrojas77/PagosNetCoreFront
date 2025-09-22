using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praxair.Negocio.BackPagosEnLinea.Objetos
{
    class CambioPassword
    {
        public int Id { get; set; }

        public int idSesion { get; set; }
        
        public DateTime Fecha { get; set; }

        public string Cadena { get; set; }
    }
}
