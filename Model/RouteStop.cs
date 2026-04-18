using System.Text.Json.Serialization;

namespace DepartureViewer.Model;

public record RouteStop(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name
);
