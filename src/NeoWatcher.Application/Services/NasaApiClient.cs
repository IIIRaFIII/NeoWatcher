using System.Text.Json;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using NeoWatcher.Domain.Dto;

namespace NeoWatcher.Application.Services;

/// <summary>
/// Класс для запроса к NASA API
/// </summary>
public class NasaApiClient
{
    private readonly HttpClient _httpClient;

    public NasaApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("NeoWatcher/1.0");
    }

    public async Task<List<NearEarthObjectRequestDto>> GetRecentNeoObjectsAsync()
    {
        var endDate = DateTime.UtcNow.Date;
        var startDate = endDate.AddDays(-3);

        var url = $"https://api.nasa.gov/neo/rest/v1/feed?start_date={startDate:yyyy-MM-dd}&end_date={endDate:yyyy-MM-dd}&api_key=e7rgaMThG2Fu6pshAdwigHlpL0PUChMkcLjth4Dw";

        Console.WriteLine($"[NASA] Запрос за период: {startDate:yyyy-MM-dd} — {endDate:yyyy-MM-dd}");

        var response = await _httpClient.GetAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"❌ NASA API ОШИБКА: {(int)response.StatusCode} {response.StatusCode}");
            Console.WriteLine($"Тело ответа: {errorBody}");
            response.EnsureSuccessStatusCode();
        }

        var json = await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        var dtos = new List<NearEarthObjectRequestDto>();

        if (root.TryGetProperty("near_earth_objects", out var nearEarthObjects))
        {
            foreach (var day in nearEarthObjects.EnumerateObject())
            {
                foreach (var item in day.Value.EnumerateArray())
                {
                    var dto = ParseToDto(item);
                    if (dto != null)
                        dtos.Add(dto);
                }
            }
        }

        Console.WriteLine($"✅ NASA: успешно получено {dtos.Count} объектов");
        return dtos;
    }

    private NearEarthObjectRequestDto? ParseToDto(JsonElement item)
    {
        try
        {
            if (!item.TryGetProperty("close_approach_data", out var caArray) || caArray.GetArrayLength() == 0)
                return null;

            var closeApproachData = caArray[0];

            var dto = new NearEarthObjectRequestDto
            {
                Id = GetString(item, "id"),
                Name = GetString(item, "name"),

                CloseApproachDate = closeApproachData.TryGetProperty("close_approach_date", out var dateProp)
                    && DateTime.TryParse(dateProp.GetString(), out var date)
                    ? date
                    : DateTime.UtcNow.Date,

                EstimatedDiameterMin = GetDouble(item, "estimated_diameter", "meters", "estimated_diameter_min"),
                EstimatedDiameterMax = GetDouble(item, "estimated_diameter", "meters", "estimated_diameter_max"),

                IsPotentiallyHazardous = GetBool(item, "is_potentially_hazardous_asteroid"),

                RelativeVelocity = GetDouble(closeApproachData, "relative_velocity", "kilometers_per_hour"),
                MissDistanceKm = GetDouble(closeApproachData, "miss_distance", "kilometers")
            };

            return dto;
        }
        catch (Exception ex)
        {
            // Логируем точную причину и сырой JSON объекта, который сломался
            Console.WriteLine($"⚠️ Ошибка парсинга одного объекта NASA: {ex.GetType().Name} - {ex.Message}");
            Console.WriteLine($"Raw JSON объекта: {item.GetRawText()}");
            return null;
        }
    }

    private static string GetString(JsonElement element, string property) =>
        element.TryGetProperty(property, out var p) ? p.GetString() ?? "" : "";

    private static double GetDouble(JsonElement element, params string[] path)
    {
        JsonElement current = element;
        foreach (var key in path)
        {
            if (!current.TryGetProperty(key, out current))
                return 0.0;
        }
        return current.TryGetDouble(out var value) ? value : 0.0;
    }

    private static bool GetBool(JsonElement element, string property) =>
        element.TryGetProperty(property, out var p) && p.GetBoolean();
}