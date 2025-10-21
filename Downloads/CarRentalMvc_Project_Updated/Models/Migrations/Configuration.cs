using System.Data.Entity.Migrations;

namespace CarRentalMvc.Models.Migrations
{
    internal sealed class Configuration : DbMigrationsConfiguration<CarRentalMvc.Models.ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(CarRentalMvc.Models.ApplicationDbContext context)
        {
            // Seed logic moved to DatabaseInitializer.Seed(), so keep empty or use context if needed
        }
    }
}
