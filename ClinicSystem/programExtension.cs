using ClinicSystem.Data.Context;
using ClinicSystem.Data.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem
{
    public static class programExtension
    {
        public static async Task MigrateAndSeedAsync(this WebApplication application)
        {
            using var scope = application.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var pendingMigrations = (await context.Database.GetPendingMigrationsAsync()).ToList();

            if(pendingMigrations.Count > 0)
            {
                logger.LogInformation($"Applying{pendingMigrations.Count} Pending Migrations");
                await context.Database.MigrateAsync();
            }
            var seedPath = Path.Combine(application.Environment.ContentRootPath, "Data", "Seeding Files");
            await ClinicDataSeeding.seedAsync(context, seedPath, logger);
        }
    }
}
