namespace SmartFoodStreet.Mobile.Models;

public class PoiModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Address { get; set; } = "";
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double RadiusMeters { get; set; }
    public int Priority { get; set; }
    public string? ImageUrl { get; set; }
    public string? AudioUrl { get; set; }
    public string? TtsScript { get; set; }
    public string? QrCodeValue { get; set; }
    public bool IsActive { get; set; }
}