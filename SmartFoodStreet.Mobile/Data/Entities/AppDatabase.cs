using SQLite;
using SmartFoodStreet.Mobile.Data.Entities;

namespace SmartFoodStreet.Mobile.Data;

public class AppDatabase
{
    private readonly SQLiteAsyncConnection _database;

    public AppDatabase(string dbPath)
    {
        _database = new SQLiteAsyncConnection(dbPath);

        _database.CreateTableAsync<PoiEntity>().Wait();
        _database.CreateTableAsync<PlaybackHistoryEntity>().Wait();
    }

    public Task<List<PoiEntity>> GetPoisAsync()
        => _database.Table<PoiEntity>().ToListAsync();

    public Task<int> SavePoiAsync(PoiEntity poi)
        => _database.InsertAsync(poi);

    public Task<int> SaveHistoryAsync(PlaybackHistoryEntity history)
        => _database.InsertAsync(history);
    public Task<int> SavePlaybackHistoryAsync(PlaybackHistoryEntity history)
    => _database.InsertAsync(history);
    public Task<List<PlaybackHistoryEntity>> GetPlaybackHistoryAsync()
    => _database.Table<PlaybackHistoryEntity>().ToListAsync();
    public Task<int> DeleteAllPoisAsync()
    => _database.DeleteAllAsync<PoiEntity>();

    public Task<int> InsertAllPoisAsync(List<PoiEntity> pois)
        => _database.InsertAllAsync(pois);
}