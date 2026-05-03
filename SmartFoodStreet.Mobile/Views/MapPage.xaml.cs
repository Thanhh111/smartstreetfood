using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using Microsoft.Maui;
using SmartFoodStreet.Mobile.Helpers;
using SmartFoodStreet.Mobile.Models;
using SmartFoodStreet.Mobile.Services;
using SmartFoodStreet.Mobile.Data.Entities;
namespace SmartFoodStreet.Mobile.Views;

public partial class MapPage : ContentPage
{
    private readonly PoiRepository _poiRepository;
    private readonly PlaybackHistoryRepository _historyRepository;
    private readonly PoiApiService _poiApiService;
    private readonly LocationService _locationService = new();
    private readonly SpeechService _speechService = new();

    private readonly List<PlaybackHistory> _playbackHistories = new();

    public MapPage(
        PoiRepository poiRepository,
        PlaybackHistoryRepository historyRepository,
        PoiApiService poiApiService)
    {
        InitializeComponent();
        _poiRepository = poiRepository;
        _historyRepository = historyRepository;
        _poiApiService = poiApiService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        FoodMap.Pins.Clear();

        var pois = await LoadPoisAsync();
        if (pois.Count == 0)
            return;

        var center = new Location(pois[0].Latitude, pois[0].Longitude);
        FoodMap.MoveToRegion(
            MapSpan.FromCenterAndRadius(center, Distance.FromKilometers(1)));

        foreach (var poi in pois)
        {
            FoodMap.Pins.Add(new Pin
            {
                Label = poi.Name,
                Address = poi.Address,
                Type = PinType.Place,
                Location = new Location(poi.Latitude, poi.Longitude)
            });
        }

        await CheckGeofenceAsync(pois);
    }
    private async Task CachePoisFromApiAsync(List<PoiModel> apiPois)
    {
        var entities = apiPois.Select(p => new PoiEntity
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Address = p.Address,
            Latitude = p.Latitude,
            Longitude = p.Longitude,
            RadiusMeters = p.RadiusMeters,
            TtsScript = p.TtsScript ?? "",
            QrCodeValue = p.QrCodeValue ?? "",
            IsActive = true
        }).ToList();

        await _poiRepository.ReplaceAllAsync(entities);
    }
    private async Task<List<PoiModel>> LoadPoisAsync()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("Đang thử lấy dữ liệu từ API...");
            var apiPois = await _poiApiService.GetAllAsync();

            System.Diagnostics.Debug.WriteLine($"API trả về {apiPois.Count} quán");

            if (apiPois.Any())
            {
                await CachePoisFromApiAsync(apiPois);

                System.Diagnostics.Debug.WriteLine("Đang dùng dữ liệu từ API");
                return apiPois;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"API lỗi: {ex.Message}");
        }

        System.Diagnostics.Debug.WriteLine("Fallback về SQLite");

        var poiEntities = await _poiRepository.GetAllAsync();

        return poiEntities
            .Where(p => p.IsActive)
            .Select(p => new PoiModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Address = p.Address,
                Latitude = p.Latitude,
                Longitude = p.Longitude,
                RadiusMeters = p.RadiusMeters,
                TtsScript = p.TtsScript,
                QrCodeValue = p.QrCodeValue
            })
            .ToList();
    }

    private async Task CheckGeofenceAsync(List<PoiModel> pois)
    {
        while (true)
        {
            var userLocation = await _locationService.GetCurrentLocationAsync();
            if (userLocation == null)
            {
                await Task.Delay(3000);
                continue;
            }

            foreach (var poi in pois)
            {
                var poiLocation = new Location(poi.Latitude, poi.Longitude);
                var distance = GeoHelper.DistanceInMeters(userLocation, poiLocation);

                if (distance <= poi.RadiusMeters && CanPlay(poi.Id))
                {
                    MarkPlayed(poi.Id);
                    await _speechService.SpeakAsync(poi.TtsScript ?? poi.Name);
                    await _historyRepository.SaveAsync(poi.Id, "GEOFENCE");
                }
            }

            await Task.Delay(5000);
        }
    }

    private bool CanPlay(int poiId)
    {
        var history = _playbackHistories.FirstOrDefault(x => x.PoiId == poiId);
        if (history == null)
            return true;

        return (DateTime.Now - history.LastPlayedAt).TotalMinutes >= 3;
    }

    private void MarkPlayed(int poiId)
    {
        var history = _playbackHistories.FirstOrDefault(x => x.PoiId == poiId);
        if (history == null)
        {
            _playbackHistories.Add(new PlaybackHistory
            {
                PoiId = poiId,
                LastPlayedAt = DateTime.Now
            });
        }
        else
        {
            history.LastPlayedAt = DateTime.Now;
        }
    }
    private async void OnOpenQrScannerClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new QrScannerPage());
    }

    private async void OnOpenAnalyticsClicked(object sender, EventArgs e)
    {
        var analyticsPage =
            IPlatformApplication.Current.Services.GetService<AnalyticsPage>();

        await Navigation.PushAsync(analyticsPage);
    }

    private async void OnOpenQrScannerClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new QrScannerPage(_historyRepository, _poiRepository));
    }

    private async void OnOpenAnalyticsClicked(object sender, EventArgs e)
    {
        var analyticsPage =
            IPlatformApplication.Current.Services.GetService<AnalyticsPage>();

        if (analyticsPage != null)
        {
            await Navigation.PushAsync(analyticsPage);
        }
    }
}