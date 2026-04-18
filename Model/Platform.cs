using System.Text.Json.Serialization;

namespace DepartureViewer.Model;

public record Platform(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("designation")] string Designation
);
