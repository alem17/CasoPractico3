using CasoPractico1.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using Microsoft.Owin.Security;
using System;
using System.Security.Claims;

namespace CasoPractico1.App_Start
{
    public class ApplicationUserManager : UserManager<ApplicationUser>
    {
        public ApplicationUserManager(IUserStore<ApplicationUser> elAlmacenDeUsuarios) : base(elAlmacenDeUsuarios)
        {
        }

        public static ApplicationUserManager Create(IdentityFactoryOptions<ApplicationUserManager> opciones, IOwinContext contexto)
        {
            var elGestorDeUsuarios = new ApplicationUserManager(new UserStore<ApplicationUser>(contexto.Get<ApplicationDbContext>()));

            elGestorDeUsuarios.PasswordValidator = new PasswordValidator
            {
                RequiredLength = 6,
                RequireNonLetterOrDigit = false,
                RequireDigit = false,
                RequireLowercase = false,
                RequireUppercase = false
            };

            elGestorDeUsuarios.UserLockoutEnabledByDefault = false;

            return elGestorDeUsuarios;
        }
    }

    public class ApplicationRoleManager : RoleManager<IdentityRole>
    {
        public ApplicationRoleManager(IRoleStore<IdentityRole, string> elAlmacenDeRoles) : base(elAlmacenDeRoles)
        {
        }

        public static ApplicationRoleManager Create(IdentityFactoryOptions<ApplicationRoleManager> opciones, IOwinContext contexto)
        {
            return new ApplicationRoleManager(new RoleStore<IdentityRole>(contexto.Get<ApplicationDbContext>()));
        }
    }

    public class ApplicationSignInManager : SignInManager<ApplicationUser, string>
    {
        public ApplicationSignInManager(ApplicationUserManager elGestorDeUsuarios, IAuthenticationManager elGestorDeAutenticacion)
            : base(elGestorDeUsuarios, elGestorDeAutenticacion)
        {
        }

        public override System.Threading.Tasks.Task<ClaimsIdentity> CreateUserIdentityAsync(ApplicationUser elUsuario)
        {
            return elUsuario.GenerarClaimsIdentityAsync((ApplicationUserManager)UserManager);
        }

        public static ApplicationSignInManager Create(IdentityFactoryOptions<ApplicationSignInManager> opciones, IOwinContext contexto)
        {
            return new ApplicationSignInManager(contexto.GetUserManager<ApplicationUserManager>(), contexto.Authentication);
        }
    }
}
