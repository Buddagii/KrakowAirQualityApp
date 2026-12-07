using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using KrakowAirQualityApp.Models;

namespace KrakowAirQualityApp.Services;

public class AirQualityService
{
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://air-quality-api.open-meteo.com/"),
        Timeout = TimeSpan.FromSeconds(10)
    };

    public async Task<AirQualityResponse?> GetAirQualityAsync()
    {
        return await _http.GetFromJsonAsync<AirQualityResponse>(
            "v1/air-quality?latitude=50.06&longitude=19.94&current=pm10,pm2_5,european_aqi,uv_index&timezone=Europe/Warsaw");
    }
}
