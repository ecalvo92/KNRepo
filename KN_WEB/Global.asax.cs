using System.Web.Helpers;
﻿using System.Web.Mvc;
using System.Web.Routing;

namespace KN_WEB
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            // Evita choques con cookies antiforgery de otras apps en el mismo host (p. ej. localhost)
            AntiForgeryConfig.CookieName = "KN_WEB_AntiForgery";

            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            //BundleConfig.RegisterBundles(BundleTable.Bundles);
        }
    }
}
