using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praxair.Negocio.BackPagosEnLinea.Utilidades
{
    class Calculo
    {
        public static double Calcular(double xValor, int idTipoPago)
        {
            //Utilidades.Log.EscribirLog("Calcular-> xValor:" + xValor + ", idTipoPago:" + idTipoPago);
            Dalc.Pago p = new Dalc.Pago();
            var registro = p.ListaCargoPago().Where(x => x.Id == idTipoPago).ToList().First();
            double dValor = double.Parse(registro.ComisionV.ToString());
            float porce = registro.ComisionP;
            double valor = Math.Round(dValor, 0);

            double valorV = 0;
            double valorP = 0;
            double comision = 0;


            valorV = valor;
            valorP = xValor - (xValor / (1 + porce));

            comision = (valorV + valorP);

            return Math.Round(comision);
        }

        public static double ObtenerValorMultipago(int idTipoPago, string referencia)
        {
            var elemento = Servicios.ListaCargoPago().Where(x => x.Id == idTipoPago).ToList().First();
            var monto = elemento.ComisionV;
            var porce = elemento.ComisionP;

            double salida = 0;
            double valor = Calcular(0, idTipoPago);
            int idx = -1;
            string refe = referencia;

            idx = refe.IndexOf("_");
            if (idx > 0)
            {
                refe = referencia.Substring(0, idx);
            }



            Utilidades.Log.EscribirLog("Valor a sumar " + valor);
            Utilidades.Log.EscribirLog("referencia " + referencia);
            string sql = @"SELECT sum(monto-comision) 
                           FROM PAH_PAGO_DETALLE VISTA 
                           WHERE ID IN (
                                        SELECT MAX(ID) 
                                        FROM PAH_PAGO_DETALLE VISTA  
                                        WHERE ID_PAGO IN (
                                                            SELECT ID 
                                                            FROM PAH_PAGO 
                                                            WHERE ID_ENLACE = :P1)
                                        GROUP BY ID_PAGO
                                        ) ";

            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P1", refe));

                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        salida = double.Parse(d[0].ToString());
                        if (porce > 0) {
                            salida = salida * porce;
                        }
                        if (monto > 0) {
                            salida = salida * monto;
                        }



                    }
                    com.Dispose();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.ToString());
                return salida;
            }
            return salida;
        }

        public static List<Datos> ObtenerMetodosPagoMultipago(string referencia)
        {
            List<Datos> salida = new List<Datos>();
            int idx = -1;
            string refe = referencia;

            idx = refe.IndexOf("_");
            if (idx > 0)
            {
                refe = referencia.Substring(0, idx);
            }

            Utilidades.Log.EscribirLog("ObtenerMetodosPagoMultipago referencia:" + refe);


            string sql = @"SELECT ID_METODOPAGO, MONTO, ID_PAGO, REFERENCIA, COMISION, ID 
                           FROM PAH_PAGO_DETALLE VISTA 
                           WHERE ID IN (
                                        SELECT MAX(ID) 
                                        FROM PAH_PAGO_DETALLE VISTA  
                                        WHERE ID_PAGO IN (
                                                            SELECT ID 
                                                            FROM PAH_PAGO 
                                                            WHERE ID_ENLACE = :P1)
                                        GROUP BY ID_PAGO
                                        ) ";

            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P1", refe));

                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        var dd = new Datos()
                        {
                            TipoPago = int.Parse(d[0].ToString()),
                            MontoPago = double.Parse(d[1].ToString()),
                            id = int.Parse(d[2].ToString()),
                            Referencia = d[3].ToString(),
                            Comision = double.Parse(d[4].ToString()),
                            idReg = int.Parse(d[5].ToString())
                        };
                        salida.Add(dd);
                        Utilidades.Log.EscribirLog("Datos construidos con éxito:" + dd.idReg);

                    }
                    com.Dispose();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.ToString());
                return salida;
            }
            return salida;
        }

        public class Datos
        {
            public int idReg;
            public int id;
            public int TipoPago { get; set; }
            public double MontoPago { get; set; }
            public string Referencia { get; set; }
            public double Comision { get; set; }
        }

        public static bool FixComision(double comision, string referencia, double monto )
        {
            bool salida = false;
            int idx = -1;
            string refe = referencia;

            string sql = @"UPDATE PAH_PAGO_DETALLE
                           SET COMISION = :P0, 
                               MONTO = :P1
                           WHERE REFERENCIA = :P2";

            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", comision));
                    com.Parameters.Add(new OracleParameter("P1", monto));
                    com.Parameters.Add(new OracleParameter("P2", refe));

                    var d = com.ExecuteNonQuery();
                    salida = (d > 0);
                }
            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.ToString());
                return salida;
            }
            return salida;
        }
    }

}
