using System.Text.Json.Serialization;

namespace DepartureViewer.Model;

public record Stop(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("transport_modes")] List<string> TransportModes,
    [property: JsonPropertyName("alerts")] List<object> Alerts
);
