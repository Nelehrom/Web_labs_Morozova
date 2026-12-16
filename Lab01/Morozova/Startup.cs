using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Morozova.Startup))]
namespace Morozova
{
    public partial class Startup {
        public void Configuration(IAppBuilder app) {
            ConfigureAuth(app);
        }
    }
}
