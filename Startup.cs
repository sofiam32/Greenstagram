using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(WebAppGreenstagram.Startup))]
namespace WebAppGreenstagram
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
