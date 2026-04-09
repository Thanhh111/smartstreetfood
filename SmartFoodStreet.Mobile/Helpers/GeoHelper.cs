using Microsoft.Maui.Devices.Sensors;

namespace SmartFoodStreet.Mobile.Helpers;

public static class GeoHelper
{
    public static double DistanceInMeters(Location from, Location to)
    {
        return Location.CalculateDistance(
            from,
            to,
            DistanceUnits.Kilometers
        ) * 1000; // đổi km → mét
    }
}