using CasoPractico1.Abstracciones.ModelosParaUI.Cuenta;
using CasoPractico1.App_Start;
using CasoPractico1.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace CasoPractico1.Controllers
{
    [Authorize]
    public class CuentaController : Controller
    {
        private ApplicationSignInManager _elGestorDeInicioDeSesion;
        private ApplicationUserManager _elGestorDeUsuarios;
        private ApplicationRoleManager _elGestorDeRoles;

        public ApplicationSignInManager ElGestorDeInicioDeSesion
        {
            get { return _elGestorDeInicioDeSesion ?? HttpContext.GetOwinContext().Get<ApplicationSignInManager>(); }
            private set { _elGestorDeInicioDeSesion = value; }
        }

        public ApplicationUserManager ElGestorDeUsuarios
        {
            get { return _elGestorDeUsuarios ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>(); }
            private set { _elGestorDeUsuarios = value; }
        }

        public ApplicationRoleManager ElGestorDeRoles
        {
            get { return _elGestorDeRoles ?? HttpContext.GetOwinContext().Get<ApplicationRoleManager>(); }
            private set { _elGestorDeRoles = value; }
        }

        [AllowAnonymous]
        public ActionResult IniciarSesion(string urlDeRetorno)
        {
            if (Request.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.UrlDeRetorno = urlDeRetorno;
            return View(new IniciarSesionDto());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> IniciarSesion(IniciarSesionDto lasCredenciales, string urlDeRetorno)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.UrlDeRetorno = urlDeRetorno;
                return View(lasCredenciales);
            }

            var elResultado = await ElGestorDeInicioDeSesion.PasswordSignInAsync(
                lasCredenciales.Correo,
                lasCredenciales.Contrasena,
                lasCredenciales.Recuerdame,
                shouldLockout: false);

            switch (elResultado)
            {
                case SignInStatus.Success:
                    return await RedireccionarSegunElRol(lasCredenciales.Correo, urlDeRetorno);
                default:
                    ModelState.AddModelError("", "Intento de inicio de sesión no válido. Verifique el correo y la contraseña.");
                    ViewBag.UrlDeRetorno = urlDeRetorno;
                    return View(lasCredenciales);
            }
        }

        [AllowAnonymous]
        public ActionResult Registrar()
        {
            if (Request.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new RegistrarUsuarioDto());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Registrar(RegistrarUsuarioDto elNuevoUsuario)
        {
            if (!ModelState.IsValid)
            {
                return View(elNuevoUsuario);
            }

            if (elNuevoUsuario.Rol != RolesDelSistema.Administrador && elNuevoUsuario.Rol != RolesDelSistema.Cliente)
            {
                ModelState.AddModelError("", "El rol seleccionado no es válido.");
                return View(elNuevoUsuario);
            }

            var elUsuario = new ApplicationUser
            {
                UserName = elNuevoUsuario.Correo,
                Email = elNuevoUsuario.Correo
            };

            var elResultado = await ElGestorDeUsuarios.CreateAsync(elUsuario, elNuevoUsuario.Contrasena);

            if (elResultado.Succeeded)
            {
                if (!ElGestorDeRoles.RoleExists(elNuevoUsuario.Rol))
                {
                    ElGestorDeRoles.Create(new Microsoft.AspNet.Identity.EntityFramework.IdentityRole(elNuevoUsuario.Rol));
                }

                await ElGestorDeUsuarios.AddToRoleAsync(elUsuario.Id, elNuevoUsuario.Rol);
                await ElGestorDeInicioDeSesion.SignInAsync(elUsuario, isPersistent: false, rememberBrowser: false);

                return await RedireccionarSegunElRol(elUsuario.UserName, null);
            }

            AgregarErrores(elResultado);
            return View(elNuevoUsuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CerrarSesion()
        {
            HttpContext.GetOwinContext().Authentication.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            return RedirectToAction("IniciarSesion", "Cuenta");
        }

        [AllowAnonymous]
        public ActionResult AccesoDenegado()
        {
            return View();
        }

        private async Task<ActionResult> RedireccionarSegunElRol(string correo, string urlDeRetorno)
        {
            if (Url.IsLocalUrl(urlDeRetorno) && !string.IsNullOrEmpty(urlDeRetorno))
            {
                return Redirect(urlDeRetorno);
            }

            var elUsuario = await ElGestorDeUsuarios.FindByNameAsync(correo);
            if (elUsuario != null && await ElGestorDeUsuarios.IsInRoleAsync(elUsuario.Id, RolesDelSistema.Administrador))
            {
                return RedirectToAction("Index", "Habitaciones");
            }

            return RedirectToAction("Index", "Reserva");
        }

        private void AgregarErrores(IdentityResult elResultado)
        {
            foreach (var elError in elResultado.Errors)
            {
                ModelState.AddModelError("", elError);
            }
        }
    }
}
