using ClinicSystem.Data.Context;
using ClinicSystem.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClinicSystem.Data.DataSeeding
{
    public static class ClinicDataSeeding
    {
        public async static Task seedAsync(ClinicDbContext context, string seedFilePath, ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if(!await context.Clinics.AnyAsync(ct))
                {
                    var clinics = LoadDataFromJsonFile<Clinic>("clinics.json", seedFilePath);
                    if(clinics.Count > 0)
                    {
                        context.Clinics.AddRange(clinics);
                        logger.LogInformation($"Seeded {clinics.Count} Clinics");
                    }
                    if (context.ChangeTracker.HasChanges())
                        await context.SaveChangesAsync(ct);
                }
            }catch(Exception ex)
            {
                logger.LogError(ex, "Data Seeding Failed.");
            }
        }
        private static List<T> LoadDataFromJsonFile<T>(string FileName, string FolderPath)
        {
            var FilePath = Path.Combine(FolderPath, FileName);

            if (!File.Exists(FilePath))
                throw new FileNotFoundException($"Seed Data File Not Found: {FilePath}");

            var data = File.ReadAllText(FilePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());

           return JsonSerializer.Deserialize<List<T>>(data, options)!;
        }
    }
}
