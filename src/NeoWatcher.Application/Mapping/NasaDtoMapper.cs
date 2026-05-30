using NeoWatcher.Domain.Dto;
using System.Text.Json;

namespace NeoWatcher.Application.Services;

public class NasaDtoMapper
{
    public NearEarthObjectRequestDto? MapToRequestDto(JsonElement nasaItem)
    {
        try
        {
            if (!nasaItem.TryGetProperty("close_approach_data", out var caArray) || caArray.GetArrayLength() == 0)
                return null;

            var closeApproachData = caArray[0];

            var dto = new NearEarthObjectRequestDto
            {
                Id = GetString(nasaItem, "id"),
                Name = GetString(nasaItem, "name"),

                CloseApproachDate = closeApproachData.TryGetProperty("close_approach_date", out var dateProp)
                    && DateTime.TryParse(dateProp.GetString(), out var date)
                    ? date
                    : DateTime.UtcNow.Date,

                EstimatedDiameterMin = GetDouble(nasaItem, "estimated_diameter", "meters", "estimated_diameter_min"),
                EstimatedDiameterMax = GetDouble(nasaItem, "estimated_diameter", "meters", "estimated_diameter_max"),

                IsPotentiallyHazardous = GetBool(nasaItem, "is_potentially_hazardous_asteroid"),

                RelativeVelocity = GetDouble(closeApproachData, "relative_velocity", "kilometers_per_hour"),
                MissDistanceKm = GetDouble(closeApproachData, "miss_distance", "kilometers")
            };

            return dto;
        }
        catch
        {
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
                return 0;
        }
        return current.TryGetDouble(out var v) ? v : 0;
    }

    private static bool GetBool(JsonElement element, string property) =>
        element.TryGetProperty(property, out var p) && p.GetBoolean();
}