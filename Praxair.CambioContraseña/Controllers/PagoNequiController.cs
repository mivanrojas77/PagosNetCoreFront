using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Praxair.CambioContraseña.Controllers
{
    public class PagoNequiController : Controller
    {
        // GET: PagoNequi
        public ActionResult Index(string telefono, string monto, string referencia)
        {
            ViewBag.Monto = monto;
            ViewBag.Referencia = referencia;
            ViewBag.tele = telefono;
            return View();
        }

        public ActionResult RealizarPagoNequi(string telefono, string monto, string referencia)
        {
            bool salida = false;
            salida = Praxair.Negocio.BackPagosEnLinea.Servicios.RealizarPagoNequi(telefono, monto, referencia);
            return base.Json(salida);
        }
    }
}