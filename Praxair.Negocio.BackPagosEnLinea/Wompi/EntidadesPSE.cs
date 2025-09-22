using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Praxair.Negocio.BackPagosEnLinea.Wompi
{
    class EntidadesPSE
    {
        public class Datum
        {
            public string financial_institution_code { get; set; }
            public string financial_institution_name { get; set; }
        }

        public class Meta
        {
        }

        public class Root
        {
            public List<Datum> data { get; set; }
            public Meta meta { get; set; }
        }

        public Root ListarEntidades() {
            //List<Datum> l = new List<Datum>();
            Root listOfObjects = new Root(); 
            string salida = "";
            var url = ConfigurationManager.AppSettings["017"];
            var llavePub = ConfigurationManager.AppSettings["012"];


            try
            {
                var request = (HttpWebRequest)WebRequest.Create(url);
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

                request.Method = "GET";
                request.ContentType = "application/json";
                request.Accept = "application/json";

                //request.Headers.Add("accept", "*/*");
                request.Headers.Add("Authorization", "Bearer " + llavePub);

                using (WebResponse response = request.GetResponse())
                {
                    using (Stream strReader = response.GetResponseStream())
                    {
                        if (strReader == null)
                            return null;
                        using (StreamReader objReader = new StreamReader(strReader))
                        {
                            salida = objReader.ReadToEnd();
                            listOfObjects = JsonConvert.DeserializeObject<Root>(salida);
                        }
                    }
                }
                return listOfObjects;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


    }
}
