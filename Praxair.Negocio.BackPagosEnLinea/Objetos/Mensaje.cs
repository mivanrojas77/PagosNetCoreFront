using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praxair.Negocio.BackPagosEnLinea.Objetos
{
    public class Mensaje
    {
        public int Id { get; set; }
        public DateTime FechaMensaje { get; set; }
        public string UsuarioLinde { get; set; }
        public string Asunto { get; set; }
        public string ContenidoMensaje { get; set; }
        public bool Leido { get; set; }
        public int IdSesion { get; set; }
        public byte[] Adjunto { get; set; }

    }
}
