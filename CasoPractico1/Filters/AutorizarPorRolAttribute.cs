using System.Web.Mvc;

namespace CasoPractico1.Filters
{
    public class AutorizarPorRolAttribute : AuthorizeAttribute
    {
        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (filterContext.HttpContext.User.Identity.IsAuthenticated)
            {
                filterContext.Result = new RedirectResult("~/Home/AccesoDenegado");
                return;
            }

            base.HandleUnauthorizedRequest(filterContext);
        }
    }
}
