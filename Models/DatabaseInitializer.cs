using System;
using System.Linq;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace CarRentalMvc.Models
{
    // Call DatabaseInitializer.Seed(); from Global.asax Application_Start for quick setup.
    public static class DatabaseInitializer
    {
        public static void Seed()
        {
            using (var db = ApplicationDbContext.Create())
            {
                var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(db));
                var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(db));

                // Create roles if not exist
                if (!roleManager.RoleExists("Admin")) roleManager.Create(new IdentityRole("Admin"));
                if (!roleManager.RoleExists("User")) roleManager.Create(new IdentityRole("User"));

                // Create admin user
                var admin = userManager.FindByName("admin");
                if (admin == null)
                {
                    admin = new ApplicationUser { UserName = "admin", Email = "admin@example.com" };
                    var res = userManager.Create(admin, "Admin@123"); // change password after first login
                    if (res.Succeeded) userManager.AddToRole(admin.Id, "Admin");
                }
                else
                {
                    // ensure admin has Admin role
                    if (!userManager.IsInRole(admin.Id, "Admin")) userManager.AddToRole(admin.Id, "Admin");
                }

                // Create sample cars if none exist
                if (!db.Cars.Any())
                {
                    db.Cars.Add(new Car { MakeModel = "Toyota Avanza", PricePerDay = 250000M, LicensePlate = "B1234CD", Status = CarStatus.Available });
                    db.Cars.Add(new Car { MakeModel = "Honda Jazz", PricePerDay = 300000M, LicensePlate = "B9876GH", Status = CarStatus.Available });
                }

                db.SaveChanges();
            }
        }
    }
}
