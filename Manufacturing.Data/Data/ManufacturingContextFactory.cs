using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Manufacturing.Data.Data
{
    public class ManufacturingContextFactory : IDesignTimeDbContextFactory<ManufacturingContext>
    {
        public ManufacturingContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ManufacturingContext>();

            optionsBuilder.UseSqlServer(
                "Server=DESKTOP-U4FTNRN;Database=DEMO;User Id=sa;Password=123456;;TrustServerCertificate=True");

            return new ManufacturingContext(optionsBuilder.Options);
        }
    }
}
