using Microsoft.SqlServer.Server;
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
    public class Nequi
    {
        private Contenido _contenido; 
        public Nequi(string numero ) {
            _contenido = new Contenido();
            _contenido.phone_number = numero;
        }
        public class Contenido
        {
            public string phone_number { get; set; }
        }

        public string TokenNequi()
        {
            var salida = "";
            var url = ConfigurationManager.AppSettings["020"];

            try
            {
                var request = (HttpWebRequest)WebRequest.Create(url);
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                string json = JsonSerializer.Serialize(_contenido);

                request.Method = "POST";
                request.ContentType = "application/json";
                request.Accept = "application/json";

                request.Headers.Add("Authorization", "Bearer " + ConfigurationManager.AppSettings["012"]);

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
                            salida = ValidarToken(salida);

                        }
                    }
                }
                return salida;
            }
            catch (WebException ex)
            {
                return salida;
            }
        }

        private string ValidarToken(string mensaje)
        {
            var texto = "\"id\":";
            var salida = "";
            int i = mensaje.IndexOf(texto);

            if (i > 0)
            {
                salida = mensaje.Substring(i + texto.Length, 49);
                salida = salida.Replace("\"", "");
                salida = salida.Replace(",", "");
                salida = salida.Trim();
            }
            return salida;
        }


        
    }
}
