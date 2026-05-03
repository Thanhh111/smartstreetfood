using SmartFoodStreet.Mobile.Models;

namespace SmartFoodStreet.Mobile.Services;

public class PoiMockService
{
    public List<PoiModel> GetSamplePois()
    {
        return new List<PoiModel>
        {
            new PoiModel
            {
                Id = 1,
                Name = "Quán Bún Bò Huế",
                Description = "Món bún bò đặc trưng, nước dùng đậm vị.",
                Address = "Điểm số 1 trên phố ẩm thực",
                Latitude = 10.7765,
                Longitude = 106.7009,
                RadiusMeters = 50,
                Priority = 1,
                TtsScript = "Đây là quán bún bò Huế nổi bật trong tuyến phố ẩm thực.",
                QrCodeValue = "POI_001"
            },
            new PoiModel
            {
                Id = 2,
                Name = "Quán Trà Sữa",
                Description = "Đồ uống mát lạnh, topping đa dạng.",
                Address = "Điểm số 2 trên phố ẩm thực",
                Latitude = 10.7770,
                Longitude = 106.7013,
                RadiusMeters = 50,
                Priority = 1,
                TtsScript = "Đây là quán trà sữa được nhiều bạn trẻ yêu thích.",
                QrCodeValue = "POI_002"
            },
            new PoiModel
            {
                Id = 3,
                Name = "Quán Đồ Nướng",
                Description = "Đồ nướng buổi tối, không khí đông vui.",
                Address = "Điểm số 3 trên phố ẩm thực",
                Latitude = 10.7775,
                Longitude = 106.7017,
                RadiusMeters = 50,
                Priority = 1,
                TtsScript = "Đây là quán đồ nướng nổi bật về đêm.",
                QrCodeValue = "POI_003"
            }
        };
    }
}