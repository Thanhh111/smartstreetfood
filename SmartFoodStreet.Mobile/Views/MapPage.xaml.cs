using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using Microsoft.Maui;
using SmartFoodStreet.Mobile.Helpers;
using SmartFoodStreet.Mobile.Models;
using SmartFoodStreet.Mobile.Services;
using SmartFoodStreet.Mobile.Views;

namespace SmartFoodStreet.Mobile.Views;

public partial class MapPage : ContentPage
{
    private readonly PoiMockService _poiService = new();
    private readonly LocationService _locationService = new();
    private readonly SpeechService _speechService = new();

    private readonly List<PlaybackHistory> _playbackHistories = new();

    public MapPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        FoodMap.Pins.Clear();

        var pois = _poiService.GetSamplePois();
        if (pois.Count == 0)
            return;

        // Zoom map theo POI đầu tiên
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

        // Bắt đầu theo dõi vị trí
        await CheckGeofenceAsync(pois);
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
                }
            }

            await Task.Delay(5000); // kiểm tra mỗi 5 giây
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
}