using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praxair.Negocio.BackPagosEnLinea.Dalc
{
    class EnvioCorreo
    {
        public bool AdicionarRegistro(string usuario, int tipo, string destino, string mensaje, string adicional) {
            bool salida = false;
            string sql = "INSERT INTO DAT_LOG_ENVIO_EMAIL(ID,USUARIO,TIPO,DESTINATARIO,MENSAJE,ADICIONAL,DERROR,DATE_AUD) VALUES(22, :P0, :P1, :P2, :P3, :P4, NULL, :P5)";

            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add("P0", usuario);
                    com.Parameters.Add("P1", tipo);
                    com.Parameters.Add("P2", destino);
                    com.Parameters.Add("P3", mensaje);
                    com.Parameters.Add("P4", adicional);
                    com.Parameters.Add("P5", DateTime.Now);

                    int d = com.ExecuteNonQuery();
                    salida = (d > 0);
                    com.Dispose();
                    con.Close();
                }
                return salida;

            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.ToString());
                return false;
            }



        }
    }
}
