using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Praxair.Negocio.BackPagosEnLinea.Wompi
{
    class OrigenPago
    {
        class Contenido { 
            public string type { get; set; }
            public string token { get; set; }
            public string acceptance_token { get; set; }
            public string customer_email { get; set; }
        }

        public string IdOrigenPago(string tipo, string token, string tokenTDC, string email) { 
            var llavePrivada = ConfigurationManager.AppSettings["015"];
            var salida = "";
            var url = ConfigurationManager.AppSettings["014"];

            try
            {
                var c = new Contenido
                {
                    type = tipo,
                    token = tokenTDC,
                    acceptance_token = token,
                    customer_email = email
                };

                var request = (HttpWebRequest)WebRequest.Create(url);
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                string json = JsonSerializer.Serialize(c);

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
                            return "";
                        using (StreamReader objReader = new StreamReader(strReader))
                        {
                            salida = objReader.ReadToEnd();
                            salida = ValidarId(salida);
                        }
                    }
                }
                return salida;
            }
            catch (Exception  ex)
            {
                return salida;
            }
        }

        private string ValidarId(string mensaje)
        {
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
    }
}
