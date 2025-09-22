using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praxair.Negocio.BackPagosEnLinea.Objetos
{
    public class Sesion
    {
        public int Id { get; set; }
        public string Usuario { get; set; }
        public string Password { get; set; }
        public string Token { get; set; }
        public DateTime UltimoAcceso { get; set; }
        public DateTime UltimoDesceso { get; set; }
        public string CorreoElectronico { get; set; }
        public int EmpId { get; set; }

    }
}
