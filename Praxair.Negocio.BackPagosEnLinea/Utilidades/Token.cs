using System;
using System.Collections.Generic;
using System.Text;

namespace Praxair.Negocio.BackPagosEnLinea.Utilidades
{
    public class Token
    {
        private Guid _g;
        public Token()
        {
            _g = Guid.NewGuid();
        }

        public string GenerarToken() {
            return _g.ToString();
        } 

        public string ObtenerToken(string usuario, string password) {
            var t = _g.ToString();
            Dalc.Sesion s = new Dalc.Sesion();
            var salida = s.ValidarSesion(usuario, password, t);
            if (salida != null)
                return salida.Token;
            else
                return System.Configuration.ConfigurationManager.AppSettings["000"].Replace("{mensaje}","Las credenciales no son correctas");
        }

        public bool ValidarToken(string usuario, string token) {
            bool salida = false;
            try
            {
                //1. Validar si es un GUID ID correcta.
                var s = Guid.Parse(token);
                //2. Valida si el GUID hace parte de las sesiones o está vencido.
                salida = new Dalc.Sesion().ValidaTokenSesion(usuario, s.ToString());
                return salida;
            }
            catch {
                return false;
            }
            
        }
        
        
    }
}
