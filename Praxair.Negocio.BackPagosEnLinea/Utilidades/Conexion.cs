using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.ManagedDataAccess.Client;

namespace Praxair.Negocio.BackPagosEnLinea.Utilidades
{
    class Conexion
    {
        string cadena = "";
        public Conexion() {
            //cadena = System.Configuration.ConfigurationManager.ConnectionStrings["Pago"].ConnectionString;
            cadena = Utilidades.Estatico.Cadena;
        }

        public OracleConnection ObtenerConexion() {
            var s = new OracleConnection(cadena);
            try
            {
                s.Open();
                return s;
            }
            catch (Exception ex){
                System.Console.Out.WriteLine(ex.ToString());
                return null;
            }
        }
    }
}
