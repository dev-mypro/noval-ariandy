using System;
using System.Threading;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace tes_case.Data
{
    public static class MigrationHelper
    {
        public static void MigrateDatabaseWithRetry(IServiceProvider services, int maxAttempts = 8)
        {
            var logger = services.GetRequiredService<ILogger<Program>>();
            var retries = 0;
            while (true)
            {
                try
                {
                    using var scope = services.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    db.Database.Migrate();
                    logger.LogInformation("Database migrated successfully");
                    break;
                }
                catch (Exception ex)
                {
                    retries++;
                    if (retries >= maxAttempts)
                    {
                        logger.LogError(ex, "Database migration failed after {Attempts} attempts", maxAttempts);
                        throw;
                    }
                    var delay = TimeSpan.FromSeconds(Math.Min(30, Math.Pow(2, retries)));
                    logger.LogWarning(ex, "Database migration failed, retrying in {Delay}s (attempt {Attempt}/{Max})", delay.TotalSeconds, retries, maxAttempts);
                    Thread.Sleep(delay);
                }
            }
        }
    }
}
