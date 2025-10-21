using Microsoft.AspNet.Identity.EntityFramework;
using System.Data.Entity;

namespace CarRentalMvc.Models
{
    public class ApplicationUser : IdentityUser
    {
        // additional profile fields can go here
    }

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
            : base("DefaultConnection")
        {
            // Database.SetInitializer(new CreateDatabaseIfNotExists<ApplicationDbContext>());
        }

        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }

        public DbSet<Car> Cars { get; set; }
        public DbSet<Rental> Rentals { get; set; }
    }
}
