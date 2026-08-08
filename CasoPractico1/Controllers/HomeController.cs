using CasoPractico1.Abstracciones.ModelosParaUI.Cuenta;
using System.Web.Mvc;

namespace CasoPractico1.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            if (User.IsInRole(RolesDelSistema.Administrador))
            {
                return RedirectToAction("Index", "Habitaciones");
            }

            if (User.IsInRole(RolesDelSistema.Cliente))
            {
                return RedirectToAction("Index", "Reserva");
            }

            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        public ActionResult AccesoDenegado()
        {
            return View("~/Views/Shared/AccesoDenegado.cshtml");
        }
    }
}
