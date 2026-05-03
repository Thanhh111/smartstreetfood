using Microsoft.Maui;
using SmartFoodStreet.Mobile.Data;
using SmartFoodStreet.Mobile.Services;
using SmartFoodStreet.Mobile.Views;

namespace SmartFoodStreet.Mobile;

public partial class App : Application
{
    private readonly PoiRepository _poiRepository;

    public App(PoiRepository poiRepository)
    {
        InitializeComponent();
        _poiRepository = poiRepository;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        SeedDatabase();

        var mapPage = IPlatformApplication.Current?.Services?.GetService<MapPage>();

        if (mapPage == null)
        {
            mapPage = new MapPage(
                IPlatformApplication.Current!.Services.GetService<PoiRepository>()!,
                IPlatformApplication.Current.Services.GetService<PlaybackHistoryRepository>()!,
                IPlatformApplication.Current.Services.GetService<PoiApiService>()!);
        }

        return new Window(new NavigationPage(mapPage));
    }

    private async void SeedDatabase()
    {
        await _poiRepository.SeedIfEmptyAsync(PoiSeedData.Get());
    }
}
