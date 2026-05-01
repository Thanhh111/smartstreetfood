using SmartFoodStreet.Mobile.Models;

namespace SmartFoodStreet.Mobile.Services;

public class AnalyticsService
{
    private readonly PlaybackHistoryRepository _historyRepository;

    public AnalyticsService(PlaybackHistoryRepository historyRepository)
    {
        _historyRepository = historyRepository;
    }

    public async Task<List<PoiAnalytics>> GetTopPoisAsync()
    {
        var histories = await _historyRepository.GetAllAsync();

        var result = histories
            .GroupBy(h => h.PoiId)
            .Select(g => new PoiAnalytics
            {
                PoiId = g.Key,
                TotalPlays = g.Count(),
                FromGeofence = g.Count(x => x.Source == "GEOFENCE"),
                FromQr = g.Count(x => x.Source == "QR")
            })
            .OrderByDescending(x => x.TotalPlays)
            .ToList();

        return result;
    }
}
