using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using TintStudios.Api.Data;

namespace TintStudios.Api.Factories
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            // Guaranteed working LocalDB connection string for Windows
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=TintStudiosDb;Trusted_Connection=True;MultipleActiveResultSets=true"
            );

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
