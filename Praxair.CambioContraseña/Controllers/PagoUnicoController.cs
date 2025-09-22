using Microsoft.AspNetCore.Mvc;

namespace Praxair.CambioContraseña.Controllers
{
    public class PagoUnicoController : Controller
    {
        private string _referencia;
        private string _monto;


        // GET: PagoUnico
        public ActionResult Index(string referencia, int empId)
        {

            ViewBag.Referencia = referencia;
            ViewBag.Monto = "-1";
            ViewBag.empId = empId;
            return View();
        }

        public ActionResult ObtenerValorAPagar(string referencia, double monto, int empId)
        {
            double salida = 0;
            salida = Praxair.Negocio.BackPagosEnLinea.Servicios.ObtenerValorAPagar(referencia, monto);
            //return base.Json(salida);
            return base.Json(salida);
        }

        public ActionResult ObtenerConsecutivoPago(string referencia, double monto)
        {
            double salida = 0;
            salida = Praxair.Negocio.BackPagosEnLinea.Servicios.ObtenerConsecutivo(referencia, monto);
            //return base.Json(salida);
            return base.Json(salida);
        }

        public ActionResult ListarCargoPago()
        {
            var salida = Praxair.Negocio.BackPagosEnLinea.Servicios.ListaCargoPago();
            //return base.Json(salida);
            return base.Json(salida);
        }

        public ActionResult ListarValorCargoPago(int id, double valor)
        {
            var salida = Praxair.Negocio.BackPagosEnLinea.Servicios.ObtenerNuevoValor(id, valor);
            return base.Json(salida);
        }

        public ActionResult RegistrarPagoDetalle(string documento, double valor, int metodo)
        {
            //var id = Praxair.Negocio.BackPagosEnLinea.Servicios.ObtenerIdSesionDocumento(documento);
            var refe = documento;
            documento = "";
            bool salida = false;
            
            salida = Praxair.Negocio.BackPagosEnLinea.Servicios.RegistrarPagoDetalle(documento, refe, valor, metodo);
            return base.Json(salida);
        }


    }
}