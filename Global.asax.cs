using System.Web.Mvc;
using System.Web.Routing;

namespace CarRentalMvc
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            // Seed database (create roles, admin user, sample cars)
            CarRentalMvc.Models.DatabaseInitializer.Seed();
        }
    }
}
