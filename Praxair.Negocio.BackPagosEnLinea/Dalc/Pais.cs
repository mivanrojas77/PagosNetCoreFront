using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Oracle.ManagedDataAccess.Client;

namespace Praxair.Negocio.BackPagosEnLinea.Dalc
{
    class Pais
    {
        public List<Objetos.Pais> Listar() {
            string sql = "SELECT ID, PAIS FROM PAB_PAIS";
            List<Objetos.Pais> l = new List<Objetos.Pais>();
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    var d = com.ExecuteReader();
                    while (d.Read()) {
                        Objetos.Pais p = new Objetos.Pais();
                        p.Id = d.GetInt32(0);
                        p.Nombre = d.GetString(1);
                        l.Add(p);
                    }
                    com.Dispose();
                    con.Close();
                }
                return l;
            }
            catch (Exception ex){
                Utilidades.Log.EscribirLog(ex.ToString());
                return l;
            }
        }
    }
}
