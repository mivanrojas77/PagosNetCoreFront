using System;
using System.Collections.Generic;
using Oracle.ManagedDataAccess.Client;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Net;
using System.Text.Json;
using System.IO;

namespace Praxair.Negocio.BackPagosEnLinea.Wompi
{
    class CompletarTDC
    {
        public void CompletartDatos(ref Wompi.PagoCompleto pago) {

            List<Objetos.PagoGeneral> salida = new List<Objetos.PagoGeneral>();
            string sql = @"select razon__cli as nombres, DECODE(NVL(TELEFO_CLI,'3607000'), '...', '3607000') as tel, domici_cli as direccion, 'CO' as pais,  NVL(REGION,'SIN REGION') AS REGION, MUN.DETA101 AS CIUDAD, NVL(CODPOS_CLI,'11001') AS CODIGOPOSTAL
                            from m_df01 INNER JOIN (select CODDE01, DETA101
                                                    from m_tabdes
                                                    where codta01 = '101') MUN ON m_df01.CIUDAD_CLI = MUN.CODDE01
                                        INNER JOIN SPV_CART_PAGOS_ONLINE PAG1 ON (PAG1.client_cta = M_DF01.client_cli)
                                        LEFT JOIN PAH_PAGO PAG ON (PAG.DOCUMENTO = PAG1.DOCUMENTO)
                                        LEFT JOIN PAH_PAGO_DETALLE DET ON (DET.ID_PAGO = PAG.ID)
                            where PAG1.DOCUMENTO = :P0";

            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", pago.reference.Substring(0,14)));

                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        CustomerData cd = new CustomerData();
                        cd.full_name = d.GetString(0);
                        if (d[1] != DBNull.Value)
                        {
                            cd.phone_number = ValidarTel(d.GetString(1)).ToString();
                        }
                        else {
                            cd.phone_number = "3607000";
                        }

                        

                        pago.customer_data = cd;

                        ShippingAddress sa = new ShippingAddress();

                        sa.address_line_1 = d.GetString(2);
                        sa.address_line_2 = "SIN DIRECCION";
                        sa.country = d.GetString(3);
                        if (d[4] != DBNull.Value)
                            sa.region = d.GetString(4);
                        else
                            sa.region = "";

                        sa.city = d.GetString(5);
                        sa.name = d.GetString(0);
                        if (d[1] != DBNull.Value)
                            sa.phone_number = ValidarTel(d.GetString(1)).ToString();
                        else
                            sa.phone_number = "3607000";
                        if (d[6] != DBNull.Value)
                            if (d.GetString(6).Trim().Length < 4)
                                sa.postal_code = "11001";
                            else
                                sa.postal_code = d.GetString(6);
                        else
                            sa.postal_code = "";
                        pago.shipping_address = sa;
                    }
                    com.Dispose();
                    con.Close();
                }
                return;
            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.ToString());
                return;
            }
        }

        public void CompletartDatos(ref Wompi.PSE.PagoCompleto pago)
        {

            List<Objetos.PagoGeneral> salida = new List<Objetos.PagoGeneral>();
            //string sql = @"select razon__cli as nombres, DECODE(NVL(TELEFO_CLI,'3607000'), '...', '3607000') as tel, domici_cli as direccion, 'CO' as pais,  NVL(REGION,'SIN REGION') AS REGION, MUN.DETA101 AS CIUDAD, NVL(CODPOS_CLI,'11001') AS CODIGOPOSTAL
            //                from m_df01 INNER JOIN (select CODDE01, DETA101
            //                                        from m_tabdes
            //                                        where codta01 = '101') MUN ON m_df01.CIUDAD_CLI = MUN.CODDE01
            //                            INNER JOIN SPV_CART_PAGOS_ONLINE PAG1 ON (PAG1.client_cta = M_DF01.client_cli)
            //                            INNER JOIN PAH_PAGO PAG ON (PAG.DOCUMENTO = PAG1.DOCUMENTO)
            //                            INNER JOIN PAH_PAGO_DETALLE DET ON (DET.ID_PAGO = PAG.ID)
            //                where DET.REFERENCIA = :P0";

            string sql = @"select razon__cli as nombres, DECODE(NVL(TELEFO_CLI,'3607000'), '...', '3607000') as tel, domici_cli as direccion, 'CO' as pais,  NVL(REGION,'SIN REGION') AS REGION, MUN.DETA101 AS CIUDAD, NVL(CODPOS_CLI,'11001') AS CODIGOPOSTAL
                            from m_df01 INNER JOIN (select CODDE01, DETA101
                                                    from m_tabdes
                                                    where codta01 = '101') MUN ON m_df01.CIUDAD_CLI = MUN.CODDE01
                                        INNER JOIN SPV_CART_PAGOS_ONLINE PAG1 ON (PAG1.client_cta = M_DF01.client_cli)
                                        INNER JOIN PAH_PAGO PAG ON (PAG.DOCUMENTO = PAG1.DOCUMENTO)
                                        LEFT JOIN PAH_PAGO_DETALLE DET ON (DET.ID_PAGO = PAG.ID)
                            where PAG.DOCUMENTO = :P0";

            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", pago.reference.Substring(0,14)));

                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        var cd = new Wompi.PSE.CustomerData ();
                        cd.full_name = d.GetString(0);
                        if (d[1] != DBNull.Value)
                            cd.phone_number = d.GetString(1);
                        else
                            cd.phone_number = "1111111";


                        pago.customer_data = cd;

                        var sa = new Wompi.PSE.ShippingAddress();

                        sa.address_line_1 = d.GetString(2);
                        sa.address_line_2 = "SIN DIRECCION";
                        sa.country = d.GetString(3);
                        if (d[4] != DBNull.Value)
                            sa.region = d.GetString(4);
                        else
                            sa.region = "";

                        sa.city = d.GetString(5);
                        sa.name = d.GetString(0);
                        if (d[1] != DBNull.Value) {
                            sa.phone_number = ValidarTel(d.GetString(1)).ToString();
                        }
                        else
                            sa.phone_number = "3607000";
                        if (d[6] != DBNull.Value)
                            {
                            if (d.GetString(6).Trim().Length <= 4 )
                                sa.postal_code = "11001";
                            else
                                sa.postal_code = d.GetString(6);
                        }
                        else
                            sa.postal_code = "";
                        pago.shipping_address = sa;
                    }
                    com.Dispose();
                    con.Close();
                }
                return;
            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.ToString());
                return;
            }
        }

        public void CompletartDatos(ref Wompi.PagoCompletoTransfer.PagoCompleto pago)
        {

            List<Objetos.PagoGeneral> salida = new List<Objetos.PagoGeneral>();
            string sql = @"select razon__cli as nombres, DECODE(NVL(TELEFO_CLI,'3607000'), '...', '3607000') as tel, domici_cli as direccion, 'CO' as pais,  NVL(REGION,'SIN REGION') AS REGION, MUN.DETA101 AS CIUDAD, NVL(CODPOS_CLI,'11001') AS CODIGOPOSTAL
                            from m_df01 INNER JOIN (select CODDE01, DETA101
                                                    from m_tabdes
                                                    where codta01 = '101') MUN ON m_df01.CIUDAD_CLI = MUN.CODDE01
                                        INNER JOIN SPV_CART_PAGOS_ONLINE PAG1 ON (PAG1.client_cta = M_DF01.client_cli)
                                        INNER JOIN PAH_PAGO PAG ON (PAG.DOCUMENTO = PAG1.DOCUMENTO)
                                        INNER JOIN PAH_PAGO_DETALLE DET ON (DET.ID_PAGO = PAG.ID)
                            where DET.REFERENCIA = :P0";

            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", pago.reference));

                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        var cd = new Wompi.PagoCompletoTransfer.CustomerData();
                        cd.full_name = d.GetString(0);
                        if (d[1] != DBNull.Value)
                            cd.phone_number = d.GetString(1);
                        else
                            cd.phone_number = "1111111";


                        pago.customer_data = cd;

                        var sa = new Wompi.PagoCompletoTransfer.ShippingAddress();

                        sa.address_line_1 = d.GetString(2);
                        sa.address_line_2 = "SIN DIRECCION";
                        sa.country = d.GetString(3);
                        if (d[4] != DBNull.Value)
                            sa.region = d.GetString(4);
                        else
                            sa.region = "";

                        sa.city = d.GetString(5);
                        sa.name = d.GetString(0);
                        if (d[1] != DBNull.Value)
                        {
                            sa.phone_number = ValidarTel(d.GetString(1)).ToString();
                        }
                        else
                            sa.phone_number = "3607000";
                        if (d[6] != DBNull.Value)
                        {
                            if (d.GetString(6).Trim().Length <= 4)
                                sa.postal_code = "11001";
                            else
                                sa.postal_code = d.GetString(6);
                        }
                        else
                            sa.postal_code = "";
                        pago.shipping_address = sa;
                    }
                    com.Dispose();
                    con.Close();
                }
                return;
            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.ToString());
                return;
            }
        }

        private int ValidarTel(string tel) {
            try{
                return int.Parse(tel);
            }
            catch {
                return 3607000;
            }
        }

        /// <summary>
        /// PAGO CON TDC
        /// </summary>
        /// <param name="pago"></param>
        /// <returns></returns>
        public bool RealizarPago(Wompi.PagoCompleto pago) {
            var retorno = false;
            var id = "";
            var estado = "";
            var salida = "";
            var llavePrivada = ConfigurationManager.AppSettings["015"];
            var url = ConfigurationManager.AppSettings["016"];
            try {
                var request = (HttpWebRequest)WebRequest.Create(url);
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                string json = JsonSerializer.Serialize(pago);

                request.Method = "POST";
                request.ContentType = "application/json";
                request.Accept = "application/json";

                //request.Headers.Add("accept", "*/*");
                request.Headers.Add("Authorization", "Bearer " + llavePrivada);

                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(json);
                    streamWriter.Flush();
                    streamWriter.Close();
                }
                using (WebResponse response = request.GetResponse())
                {
                    using (Stream strReader = response.GetResponseStream())
                    {
                        if (strReader == null)
                            return retorno;
                        using (StreamReader objReader = new StreamReader(strReader))
                        {
                            salida = objReader.ReadToEnd();
                            id = ValidarId(salida);
                            estado = ValidarEstado(salida);

                            if (estado == "VALID" || estado == "PENDING")
                            {
                                if (ValidarTransaccion(id))
                                {
                                    double comision = 0;
                                    double xValor = pago.amount_in_cents / 100;
                                    comision = Utilidades.Calculo.Calcular(xValor, 2);

                                    new Dalc.Pago().ActualizaPagoDetalle(id, pago.reference, xValor, 2, comision);
                                    retorno = true;
                                }
                                else {
                                    new Dalc.Pago().ActualizaPagoDetalle(id, pago.reference, 0, 2, 0);
                                    retorno = false;
                                }
                                    
                            }
                            else
                            {
                                new Dalc.Pago().ActualizaPagoDetalle(id, pago.reference, 0, 2,0);
                                retorno = false;
                            }
                        }
                    }
                }
            }
            catch(Exception ex) {
                retorno = false;
                Utilidades.Log.EscribirLog("Error Pago TDC: " + ex.ToString());
            }

            return retorno;
        }

        public bool RealizarPago(Wompi.PagoCompletoTransfer.PagoCompleto pago)
        {
            var retorno = false;
            var id = "";
            var estado = "";
            var salida = "";
            var llavePrivada = ConfigurationManager.AppSettings["015"];
            var url = ConfigurationManager.AppSettings["016"];
            try
            {
                var request = (HttpWebRequest)WebRequest.Create(url);
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                string json = JsonSerializer.Serialize(pago);

                request.Method = "POST";
                request.ContentType = "application/json";
                request.Accept = "application/json";

                //request.Headers.Add("accept", "*/*");
                request.Headers.Add("Authorization", "Bearer " + llavePrivada);

                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(json);
                    streamWriter.Flush();
                    streamWriter.Close();
                }
                using (WebResponse response = request.GetResponse())
                {
                    using (Stream strReader = response.GetResponseStream())
                    {
                        if (strReader == null)
                            return retorno;
                        using (StreamReader objReader = new StreamReader(strReader))
                        {
                            salida = objReader.ReadToEnd();
                            id = ValidarId(salida);
                            estado = ValidarEstado(salida);

                            if (estado == "VALID" || estado == "PENDING")
                            {
                                if (ValidarTransaccion(id))
                                {
                                    double xValor = pago.amount_in_cents / 100;
                                    //OBTENER EL LISTADO DE LOS DETALLES DE PAGO

                                    double comision = 0;

                                    comision = Utilidades.Calculo.Calcular(xValor, 4);

                                    new Dalc.Pago().ActualizaPagoDetalle(id, pago.reference, xValor, 4, comision);
                                    retorno = true;
                                }
                                else
                                {
                                    new Dalc.Pago().ActualizaPagoDetalle(id, pago.reference, 0, 4, 0);
                                    retorno = false;
                                }

                            }
                            else
                            {
                                new Dalc.Pago().ActualizaPagoDetalle(id, pago.reference, 0, 4,0);
                                retorno = false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                retorno = false;
                Utilidades.Log.EscribirLog("Error Pago Transferencia: " + ex.ToString());
            }

            return retorno;
        }

        public bool RealizarPago(Wompi.PSE.PagoCompleto pago, bool sinAsocio = false)
        {
            var retorno = false;
            var id = "";
            var estado = "";
            var salida = "";
            var llavePrivada = ConfigurationManager.AppSettings["015"];
            var url = ConfigurationManager.AppSettings["016"];
            try
            {
                var request = (HttpWebRequest)WebRequest.Create(url);
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                string json = JsonSerializer.Serialize(pago);

                request.Method = "POST";
                request.ContentType = "application/json";
                request.Accept = "application/json";

                //request.Headers.Add("accept", "*/*");
                request.Headers.Add("Authorization", "Bearer " + llavePrivada);

                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(json);
                    streamWriter.Flush();
                    streamWriter.Close();
                }
                using (WebResponse response = request.GetResponse())
                {
                    using (Stream strReader = response.GetResponseStream())
                    {
                        if (strReader == null)
                            return retorno;
                        using (StreamReader objReader = new StreamReader(strReader))
                        {
                            salida = objReader.ReadToEnd();
                            id = ValidarId(salida);
                            estado = ValidarEstado(salida);

                            if (estado == "VALID" || estado == "PENDING")
                            {

                                if (ValidarTransaccion(id))
                                {
                                    if (!sinAsocio) {
                                        double comision = 0;
                                        double xValor = pago.amount_in_cents / 100;
                                        comision = Utilidades.Calculo.Calcular(xValor, 1);
                                        new Dalc.Pago().ActualizaPagoDetalle(id, pago.reference, xValor, 1, comision);
                                    }
                                    
                                    retorno = true;
                                }
                                else {
                                    if (!sinAsocio)
                                        new Dalc.Pago().ActualizaPagoDetalle(id, pago.reference, 0, 1, 0);
                                    retorno = false;
                                }
                            }
                            else
                            {
                                if (!sinAsocio)
                                    new Dalc.Pago().ActualizaPagoDetalle(id, pago.reference, 0, 1,0);
                                retorno = false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                retorno = false;
                Utilidades.Log.EscribirLog("Error Pago TDC: " + ex.ToString());

            }

            return retorno;
        }

        private bool ValidarTransaccion(string id) {

            System.Threading.Thread.Sleep(7500);
            var llavePublica = ConfigurationManager.AppSettings["012"];
            var llavePrivada = ConfigurationManager.AppSettings["015"];
            var salida = false;
            var mensaje = "";
            var url = ConfigurationManager.AppSettings["016"] + '/' +  id;

            try
            {

                var request = (HttpWebRequest)WebRequest.Create(url);
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

                request.Method = "GET";
                request.ContentType = "application/json";
                request.Accept = "application/json";

                //request.Headers.Add("accept", "*/*");
                //request.Headers.Add("Authorization", "Bearer " + llavePublica);
                //request.Headers.Add("Authorization", "Bearer " + llavePrivada);

                using (WebResponse response = request.GetResponse())
                {
                    using (Stream strReader = response.GetResponseStream())
                    {
                        if (strReader == null)
                            salida =  false;
                        using (StreamReader objReader = new StreamReader(strReader))
                        {
                            mensaje = objReader.ReadToEnd();
                            mensaje = ValidarEstado(mensaje);
                            Utilidades.Log.EscribirLog("Consulta. transacción=" + id + " estado final: " + mensaje);
                            salida = (mensaje == "APPROVED");
                        }
                    }
                }
                return salida;
            }
            catch (Exception ex)
            {
                return salida;
            }
       
        }

        private string ValidarId(string mensaje) {
            var texto = "{\"id\":";
            var salida = "";
            int i = mensaje.IndexOf(texto);
            int j = mensaje.IndexOf(",");

            if (i > 0)
            {
                salida = mensaje.Substring(i + texto.Length, j - i - texto.Length); ;
                salida = salida.Replace("\"", "");
                salida = salida.Replace(",", "");
                salida = salida.Trim();
            }
            return salida;

        }

        private string ValidarEstado(string mensaje)
        {
            var texto = "\"status\":";
            var salida = "";
            int i = mensaje.IndexOf(texto);
            int j = mensaje.Substring(i).IndexOf(",");

            if (i > 0)
            {
                j += i;
                salida = mensaje.Substring(i + texto.Length, j - i - texto.Length); ;
                salida = salida.Replace("\"", "");
                salida = salida.Replace(",", "");
                salida = salida.Trim();
            }
            return salida;
        }
    }
}
