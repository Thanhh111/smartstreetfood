using Microsoft.Extensions.DependencyInjection;
using SmartFoodStreet.Mobile.Data;
using ZXing.Net.Maui.Controls;
using SmartFoodStreet.Mobile.Services;
using SmartFoodStreet.Mobile.Views;
namespace SmartFoodStreet.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiMaps()
            .UseBarcodeReader()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });
        builder.Services.AddSingleton<AppDatabase>(
        s => new AppDatabase(DatabaseConstants.DatabasePath));
        builder.Services.AddSingleton<PoiRepository>();
        builder.Services.AddSingleton<PlaybackHistoryRepository>();
        builder.Services.AddSingleton<AnalyticsService>();
        builder.Services.AddTransient<MapPage>();
        builder.Services.AddTransient<AnalyticsPage>();
        builder.Services.AddHttpClient<PoiApiService>(client =>
        {
            client.BaseAddress = new Uri("http://10.0.2.2:5263/");
        });
        return builder.Build();
    }
}