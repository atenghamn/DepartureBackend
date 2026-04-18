using System.Text.Json.Serialization;

namespace DepartureViewer.Model;

public record StopRef(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name
);
