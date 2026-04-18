using System.Text.Json.Serialization;

namespace DepartureViewer.Model;

public record Route(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("transport_mode")] string TransportMode,
    [property: JsonPropertyName("direction")] string Direction,
    [property: JsonPropertyName("origin")] RouteStop Origin,
    [property: JsonPropertyName("destination")] RouteStop Destination
);
