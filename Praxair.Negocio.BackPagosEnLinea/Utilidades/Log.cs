using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.ManagedDataAccess.Client;
namespace Praxair.Negocio.BackPagosEnLinea.Utilidades
{
    public class Log
    {

        private OracleConnection con;
        
        public static void EscribirLog(string mensaje) {
            using (OracleConnection con = new Utilidades.Conexion().ObtenerConexion()) {
                OracleCommand com = new OracleCommand("INSERT INTO PAH_LOG(ID, FECHA, MENSAJE) VALUES(PAH_LOG_SEQ.NEXTVAL, SYSDATE, :MENSAJE)");
                com.Connection = con;
                com.Parameters.Add("MENSAJE", mensaje);
                com.ExecuteNonQuery();
                con.Close();
                con.Dispose();
                com.Dispose();
            }
        }
    }
}
