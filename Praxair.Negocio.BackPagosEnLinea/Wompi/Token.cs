using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.IO;
using System.Net.Http;
using Newtonsoft.Json;

namespace Praxair.Negocio.BackPagosEnLinea.Wompi
{
    class Token
    {
        public string GenerarToken()
        {
            string salida = "";
            var url = ConfigurationManager.AppSettings["011"] + ConfigurationManager.AppSettings["012"];
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(url);

            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            HttpResponseMessage response = client.GetAsync("").Result;

            if (response.IsSuccessStatusCode)
            {
                salida = response.Content.ReadAsStringAsync().Result;
                salida = ValidarToken(salida).Replace("permalink:h", "");
            }
            return salida;
        }

        private string ValidarToken(string mensaje) {
            var texto = "{\"acceptance_token\":";
            var salida = "";
            int i = mensaje.IndexOf(texto);

            if (i > 0)
            {
                salida = mensaje.Substring(i + texto.Length, 353) ;
                salida = salida.Replace("\"", "");
                salida = salida.Replace(",", "");
                salida = salida.Trim();
            }
            return salida;
        }



    }
}
