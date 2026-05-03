using SmartFoodStreet.Mobile.Services;

namespace SmartFoodStreet.Mobile.Views;

public partial class AnalyticsPage : ContentPage
{
    private readonly AnalyticsService _analyticsService;

    public AnalyticsPage(AnalyticsService analyticsService)
    {
        InitializeComponent();
        _analyticsService = analyticsService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var data = await _analyticsService.GetTopPoisAsync();
        AnalyticsList.ItemsSource = data;
    }
}
