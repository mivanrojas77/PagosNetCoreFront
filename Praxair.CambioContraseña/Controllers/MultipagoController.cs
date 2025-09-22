using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Praxair.CambioContraseña.Controllers
{
    public class MultipagoController : Controller
    {
        private string _referencia;
        private string _monto;

        public ActionResult Index(string objeto)
        {
            double suma = 0;
            var m = Regex.Replace(objeto, @"\r\n", string.Empty);
            Praxair.Negocio.BackPagosEnLinea.Utilidades.Log.EscribirLog(m);
            m = m.Replace("},{", "*");
            m = m.Replace("[", "");
            m = m.Replace("]", "");
            m = m.Replace("{", "");
            m = m.Replace("}", "");
            m = m.Replace("checked", "check");
            m = m.Replace("\"EmpId\"", "EmpId");
            m = m.Replace("\"Documento\"", "Documento");
            m = m.Replace("\"Monto\"", "Monto");
            m = m.Replace("\"Porcentaje\"", "Porcentaje");
            m = m.Replace("\"check\"", "check");

            Praxair.Negocio.BackPagosEnLinea.Utilidades.Log.EscribirLog("m resultante: " + m);

            var lista = m.Split('*');

            Praxair.Negocio.BackPagosEnLinea.Utilidades.Log.EscribirLog("Lista: " + lista.Count());


            int i = 1;
            var objetos = CargarObjeto(lista);

            Praxair.Negocio.BackPagosEnLinea.Utilidades.Log.EscribirLog("Objetos de la lista: " + objetos.Count());

            var empid = "";
            foreach (var o in objetos)
            {
                if (i == 1) {
                    _referencia = o.Documento;
                }
                suma += double.Parse(o.Porcentaje);
                empid = o.EmpId.ToString();
                
                var s = Praxair.Negocio.BackPagosEnLinea.Servicios.RegistrarPagoPrincipalMultipago(o.Documento, double.Parse(o.Monto), _referencia);
                i++;
            }
            _monto = suma.ToString();
            //var url = string.Format(@"/Pago/Index?monto={0}&referencia={1}&empId={2}&mp=t", _monto, _referencia, empid);
            var url = string.Format("../IU/Pago/Index?monto={0}&referencia={1}&empId={2}&mp=t", _monto, _referencia, empid);
            return Redirect(url); 
        }

        private List<Praxair.Negocio.BackPagosEnLinea.Objetos.Grilla> CargarObjeto(string[] pagos)
        {
            List<Praxair.Negocio.BackPagosEnLinea.Objetos.Grilla> s = new List<Negocio.BackPagosEnLinea.Objetos.Grilla>();
            foreach (var p in pagos)
            {
                Praxair.Negocio.BackPagosEnLinea.Utilidades.Log.EscribirLog("Objetos p: " + p);
                var j = "{" + p + "}";
                Praxair.Negocio.BackPagosEnLinea.Objetos.Grilla g = new Negocio.BackPagosEnLinea.Objetos.Grilla();
                g = JsonConvert.DeserializeObject<Praxair.Negocio.BackPagosEnLinea.Objetos.Grilla>(j);
                int idx = -1;
                idx = g.Monto.IndexOf(".");
                if (idx > 0) {
                    g.Monto = g.Monto.Substring(0, idx);
                }

                idx = g.Porcentaje.IndexOf(".");
                if (idx > 0)
                {
                    g.Porcentaje = g.Porcentaje.Substring(0, idx);
                }

                double valorPagosEfecuados = Praxair.Negocio.BackPagosEnLinea.Servicios.TotalPagosDetalle(g.Documento);
                double vMonto = double.Parse(g.Monto) -  valorPagosEfecuados;
                g.Monto = vMonto.ToString();
                s.Add(g);
            }
            return s;
        }
    }
}
