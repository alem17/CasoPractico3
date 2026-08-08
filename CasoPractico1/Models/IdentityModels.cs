using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System.Data.Entity;
using System.Security.Claims;
using System.Threading.Tasks;

namespace CasoPractico1.Models
{
    public class ApplicationUser : IdentityUser
    {
        public async Task<ClaimsIdentity> GenerarClaimsIdentityAsync(UserManager<ApplicationUser> elGestorDeUsuarios)
        {
            var laIdentidadDelUsuario = await elGestorDeUsuarios.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
            return laIdentidadDelUsuario;
        }
    }

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext() : base("Contexto", throwIfV1Schema: false)
        {
            Database.SetInitializer<ApplicationDbContext>(null);
        }

        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }
    }
}
