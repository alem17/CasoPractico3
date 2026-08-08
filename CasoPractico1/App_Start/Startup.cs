using Microsoft.Owin;
using Owin;

[assembly: OwinStartup(typeof(CasoPractico1.App_Start.Startup))]

namespace CasoPractico1.App_Start
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
