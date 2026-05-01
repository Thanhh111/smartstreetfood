using SmartFoodStreet.Mobile.Data;
using SmartFoodStreet.Mobile.Data.Entities;

namespace SmartFoodStreet.Mobile.Services;

public class PoiRepository
{
    private readonly AppDatabase _database;

    public PoiRepository(AppDatabase database)
    {
        _database = database;
    }

    public async Task<List<PoiEntity>> GetAllAsync()
    {
        return await _database.GetPoisAsync();
    }

    public async Task SeedIfEmptyAsync(IEnumerable<PoiEntity> seedData)
    {
        var existing = await _database.GetPoisAsync();
        if (existing.Any())
            return;

        foreach (var poi in seedData)
        {
            await _database.SavePoiAsync(poi);
        }
    }
}
