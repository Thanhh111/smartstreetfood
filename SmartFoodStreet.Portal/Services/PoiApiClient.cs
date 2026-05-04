using System.Net.Http.Json;
using SmartFoodStreet.Portal.Models;

namespace SmartFoodStreet.Portal.Services;

public class PoiApiClient
{
    private readonly HttpClient _httpClient;

    public PoiApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<PoiDto>> GetAllAsync()
    {
        var pois = await _httpClient.GetFromJsonAsync<List<PoiDto>>("api/Pois");
        return pois ?? new List<PoiDto>();
    }

    public async Task<PoiDto?> GetByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<PoiDto>($"api/Pois/{id}");
    }

    public async Task<bool> CreateAsync(PoiDto poi)
    {
        var response = await _httpClient.PostAsJsonAsync("api/Pois", poi);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(PoiDto poi)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/Pois/{poi.Id}", poi);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/Pois/{id}");
        return response.IsSuccessStatusCode;
    }
}