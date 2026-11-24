using GymManagementSystem.DAL.Data.DataSeeding;
using GymManagementSystem.DAL.Data.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.PL
{
    public static class ProgramExtensions
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app) 
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var seedFilePath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");

            var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
            {
                logger.LogInformation($"Applying {pendingMigrations.Count()} pending migrations");
                await dbContext.Database.MigrateAsync();
            }


            await DataSeeding.SeedDataAsync(dbContext, seedFilePath, logger);
        }
    }
}
