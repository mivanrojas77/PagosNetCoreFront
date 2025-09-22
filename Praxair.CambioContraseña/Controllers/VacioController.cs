using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
//using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;

namespace Praxair.CambioContraseña.Controllers
{
    public class VacioController : Controller
    {
        // GET: Vacio
        public ActionResult Index()
        {
            return View();
        }
    }
}