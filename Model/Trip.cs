using System.Text.Json.Serialization;

namespace DepartureViewer.Model;

public record Trip(
    [property: JsonPropertyName("trip_id")] string TripId,
    [property: JsonPropertyName("start_date")] string StartDate
);
