using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Programări_Salon_Proiect_Data.Data
{
    public class SalonDbContextFactory : IDesignTimeDbContextFactory<SalonDbContext>
    {
        public SalonDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<SalonDbContext>();

            var connectionString =
                "Server=localhost,1433;Database=ProgramariSalon;User Id=sa;Password=25Noiembrie@2004;TrustServerCertificate=True;";

            optionsBuilder.UseSqlServer(connectionString);

            return new SalonDbContext(optionsBuilder.Options);
        }
    }
}