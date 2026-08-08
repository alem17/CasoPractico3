using CasoPractico1.Abstracciones.ModelosParaUI.Cuenta;
using Microsoft.AspNet.Identity.EntityFramework;

namespace CasoPractico1.App_Start
{
    public static class RoleSeeder
    {
        public static void CrearRolesSiNoExisten(ApplicationRoleManager elGestorDeRoles)
        {
            if (!elGestorDeRoles.RoleExists(RolesDelSistema.Administrador))
            {
                elGestorDeRoles.Create(new IdentityRole(RolesDelSistema.Administrador));
            }

            if (!elGestorDeRoles.RoleExists(RolesDelSistema.Cliente))
            {
                elGestorDeRoles.Create(new IdentityRole(RolesDelSistema.Cliente));
            }
        }
    }
}
