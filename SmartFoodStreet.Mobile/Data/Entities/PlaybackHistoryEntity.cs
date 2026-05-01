using SQLite;

namespace SmartFoodStreet.Mobile.Data.Entities;

[Table("playback_history")]
public class PlaybackHistoryEntity
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public int PoiId { get; set; }

    public string Source { get; set; } = "";
    // "GEOFENCE" | "QR"

    public DateTime PlayedAt { get; set; }
}