using Microsoft.Maui.Devices.Sensors;
using SmartFoodStreet.Mobile.Helpers;

namespace SmartFoodStreet.Mobile.Services;

public class LocationService
{
    public async Task<Location?> GetCurrentLocationAsync()
    {
        var granted = await PermissionHelper.EnsureLocationPermissionAsync();
        if (!granted) return null;

        try
        {
            var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
            var location = await Geolocation.Default.GetLocationAsync(request);
            return location;
        }
        catch
        {
            return null;
        }
    }
}