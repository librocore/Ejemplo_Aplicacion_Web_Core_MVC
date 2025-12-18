using Microsoft.AspNetCore.Mvc;

namespace Ejemplo_Aplicacion_Web_Core_MVC.Controllers
{
    public class SaludoController : Controller
    {
        public IActionResult Index()
        {
            string mensaje = "Creación de una primera aplicación Web con ASP.NET Core.";
            ViewBag.MensajeSaludo = mensaje;
            return View("Index");
        }                
    }
}
