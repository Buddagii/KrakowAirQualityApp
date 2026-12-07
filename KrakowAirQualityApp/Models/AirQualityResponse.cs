
using System.Text.Json.Serialization;

namespace KrakowAirQualityApp.Models;

public record AirQualityResponse(
    [property: JsonPropertyName("current")] AirQualityCurrent? Current
);

public record AirQualityCurrent(
    [property: JsonPropertyName("pm10")] double? Pm10,
    [property: JsonPropertyName("pm2_5")] double? Pm25,
    [property: JsonPropertyName("european_aqi")] int? EuropeanAqi,
    [property: JsonPropertyName("uv_index")] double? UvIndex
);
