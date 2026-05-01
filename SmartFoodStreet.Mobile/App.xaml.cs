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
        return new Window(new NavigationPage(new MapPage()));
    }

    private async void SeedDatabase()
    {
        await _poiRepository.SeedIfEmptyAsync(PoiSeedData.Get());
    }
}
