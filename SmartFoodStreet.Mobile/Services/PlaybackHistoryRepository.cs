using SmartFoodStreet.Mobile.Data;
using SmartFoodStreet.Mobile.Data.Entities;

namespace SmartFoodStreet.Mobile.Services;

public class PlaybackHistoryRepository
{
    private readonly AppDatabase _database;

    public PlaybackHistoryRepository(AppDatabase database)
    {
        _database = database;
    }

    public async Task SaveAsync(int poiId, string source)
    {
        var history = new PlaybackHistoryEntity
        {
            PoiId = poiId,
            Source = source,
            PlayedAt = DateTime.Now
        };

        await _database.SavePlaybackHistoryAsync(history);
    }

    public async Task<List<PlaybackHistoryEntity>> GetAllAsync()
    {
        return await _database.GetPlaybackHistoryAsync();
    }
}