using Microsoft.EntityFrameworkCore;
using MVC02.Contexts;
using MVC02.Entities;

namespace MVC02.DataSeeding
{
    public static class GymDataSeeding
    {
        //private static List<T> LoadDataFromJson(string FileName, string FolderPath)
        //{
        //    var FilePath = Path.Combine(FolderPath, FileName);

        //    if (!File.Exists(FilePath))
        //        throw new FileNotFoundException($"File not found ");

        //    var data = File.ReadAllText(FilePath);
        //    var options = new JsonSerializerOptions
        //    {
        //        PropertyNameCaseInsensitive = true
        //    };
        //    return JsonSerializer.Deserialize<List<T>>(data, options) ?? new List<T>();
        //}
        //public static async Task SeedAsync(GymDbContext dbContext, string seedFolderPath, ILogger logger, CancellationToken ct = default)
        //{
        //    try
        //    {
        //        if (!await dbContext.Plans.AnyAsync(ct))
        //        {
        //            var plans = LoadDataFromJsonFile<PLan>(Fitelaae: "plans. json", seedFolderPath);
        //            if (plans.Count > 0)
        //            {
        //                dbContext.Plans.AddRange(plans); //added locally in RAM
        //                Logger.LogInformation($"Seeded {plans.Count} plans in RAM");

        //            }
        //        }
        //        if (dbContext.ChangeTracker.HasChanges())
        //            await dbContext.SaveChangesAsync(ct);
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.LogError(ex, "An error occurred while seeding the database.");
        //        throw;
        //    }
        //}
    }
}
