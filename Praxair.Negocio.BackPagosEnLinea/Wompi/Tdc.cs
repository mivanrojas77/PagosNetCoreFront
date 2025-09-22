using System.Configuration;
using System.Net;
using System.Text.Json;

namespace Praxair.Negocio.BackPagosEnLinea.Wompi
{
    class Tdc
    {
        private class Contenido {
            public string number { get; set; }
            public string cvc { get; set; }
            public string exp_month { get; set; }
            public string exp_year { get; set; }
            public string card_holder { get; set; }
        }

        public string TokenTDC(string correo, string tdc, int _cvc, int mes, int anho, string nombre) {
            var salida = "";
            var url = ConfigurationManager.AppSettings["013"];

            try
            {
                var c = new Contenido
                {
                    number = tdc.ToString(),
                    cvc = _cvc.ToString().PadLeft(3,'0'),
                    exp_month = mes.ToString("D2"),
                    exp_year = anho.ToString(),
                    card_holder = nombre
                };

                

                var request = (HttpWebRequest)WebRequest.Create(url);
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                string json = JsonSerializer.Serialize(c);

                request.Method = "POST";
                request.ContentType = "application/json";
                request.Accept = "application/json";

                //request.Headers.Add("accept", "*/*");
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
            //{ "status":"CREATED","data":{ "id":"tok_test_9902_0D48C081eAd3fa4bf3c1edCF1ab6241e","created_at":"2021-04-22T08:33:12.121+00:00","brand":"VISA","name":"VISA-4242","last_four":"4242","bin":"424242","exp_year":"28","exp_month":"08","card_holder":"MOISES ROJAS","expires_at":"2021-10-19T08:33:11.000Z"} }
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
