using GymManagementSystem.DAL.Data.DbContexts;
using GymManagementSystem.DAL.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GymManagementSystem.DAL.Data.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedDataAsync(GymDbContext dbContext,
                                               string seedFilePath,    
                                               ILogger logger,
                                               CancellationToken ct = default)
        {
            try 
            {
                if (!await dbContext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDateFromJsonFile<Plan>("gym_plans.json", seedFilePath);
                    if (plans.Count > 0)
                    {
                        dbContext.AddRange(plans);
                        logger.LogInformation($"Plans  seeded {plans.Count}.");
                    }
                }
                if (dbContext.ChangeTracker.HasChanges()) 
                {
                    await dbContext.SaveChangesAsync(ct);
                }
            }
            catch(Exception ex)
            {
               logger.LogError(ex, "An error occurred while seeding plans into the database.");
                throw;
            }

        }
        private static List<T> LoadDateFromJsonFile<T>(string fileName, string folderPath)
        {
            var filePath = Path.Combine(folderPath, fileName);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"File not found: {filePath}");
            }
            var jsonData = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(jsonData, options) ?? [];
        }
    }
}
