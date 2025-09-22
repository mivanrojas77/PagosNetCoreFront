using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Praxair.CambioContraseña.Controllers
{
    public class PagoTDDController : Controller
    {
        private const int IdPago = 5;
        // GET: PagoTDD
        public ActionResult Index(string monto, string referencia)
        {
            ViewBag.Monto = (double.Parse(monto) / 100).ToString();
            ViewBag.Referencia = referencia;
            return View();
        }

        public ActionResult RealizarPagoTDC(string correo, string tdc, int cvc, int mes, int anho, string nombre, int cuotas, string monto, string referencia)
        {
            bool salida = false;
            salida = Praxair.Negocio.BackPagosEnLinea.Servicios.RealizarPagoTDD(correo, tdc, cvc, mes, anho, nombre, cuotas, monto, referencia);
            return base.Json(salida);
        }
    }
}