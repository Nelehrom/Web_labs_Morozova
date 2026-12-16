using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using Morozova.Models;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;

namespace Morozova
{
    public class Global : HttpApplication
    {
        protected void Application_Error(object sender, EventArgs e)
        {
            var error = Server.GetLastError();
            Morozova.Logic.ExceptionUtility.LogException(error, "Application_Error");
            // Leave the exception available to ELMAH and the configured customErrors handler.
        }

        void Application_Start(object sender, EventArgs e)
        {
            // Код, выполняемый при запуске приложения
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            Database.SetInitializer(new ProductDatabaseInitializer());
            Morozova.Logic.RoleActions.AddUserAndRole();
        }
    }
}