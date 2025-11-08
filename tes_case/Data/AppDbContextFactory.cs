using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace tes_case.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            
            // Use a dummy connection string for migration generation
            // The real connection will be provided at runtime via appsettings or env vars
            var connectionString = "Server=localhost;Port=3306;Database=tes_case;User=root;Password=dummy;";
            
            optionsBuilder.UseMySql(connectionString, 
                new MySqlServerVersion(new Version(8, 0, 21)));
            
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
