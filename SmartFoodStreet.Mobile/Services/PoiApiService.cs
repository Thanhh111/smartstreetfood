using System.Net.Http.Json;
using SmartFoodStreet.Mobile.Models;

namespace SmartFoodStreet.Mobile.Services;

public class PoiApiService
{
    private readonly HttpClient _httpClient;

    public PoiApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<PoiModel>> GetAllAsync()
    {
        var pois = await _httpClient.GetFromJsonAsync<List<PoiModel>>("api/Pois");
        return pois ?? new List<PoiModel>();
    }
}