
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

    public async Task<AirQualityResponse?> GetAirQualityAsync(string city)
    {
        var (latitude, longitude) = city switch
        {
            "Kraków" => ("50.0614", "19.9366"),
            "Gdańsk" => ("54.3523", "18.6491"),
            "Warszawa" => ("52.2298", "21.0118"),
            "Katowice" => ("50.2597", "19.0217"),
            "Zakopane" => ("49.2990", "19.9490"),
            _ => throw new ArgumentException("Unknown city.")
        };

        string url =
            $"v1/air-quality?latitude={latitude}&longitude={longitude}" +
            "&current=pm10,pm2_5,european_aqi,uv_index" +
            "&timezone=Europe/Warsaw";

        return await _http.GetFromJsonAsync<AirQualityResponse>(url);
    }
}
