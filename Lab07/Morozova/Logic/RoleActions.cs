using System;
using System.IO;
using System.Linq;
using System.Web.Hosting;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Morozova.Models;

namespace Morozova.Logic
{
    public static class RoleActions
    {
        public const string Role = "canEdit";
        private const string Login = "admin@morozova.local";
        public static void AddUserAndRole()
        {
            using (var db = new ApplicationDbContext())
            using (var roles = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(db)))
            using (var users = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(db)))
            {
                if (!roles.RoleExists(Role)) Check(roles.Create(new IdentityRole(Role)));
                string path = HostingEnvironment.MapPath("~/App_Data/AdminLogin.txt");
                var admin = users.FindByName(Login);
                if (admin == null)
                {
                    if (!File.Exists(path))
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(path));
                        string secret = Guid.NewGuid().ToString("N") + "aA!";
                        File.WriteAllLines(path, new[] { Login, secret });
                    }
                    string password = File.ReadAllLines(path)[1];
                    admin = new ApplicationUser { UserName = Login, Email = Login };
                    Check(users.Create(admin, password));
                }
                if (!users.IsInRole(admin.Id, Role)) Check(users.AddToRole(admin.Id, Role));
            }
        }
        private static void Check(IdentityResult result)
        {
            if (!result.Succeeded) throw new InvalidOperationException(string.Join("; ", result.Errors));
        }
    }
}