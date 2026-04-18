using System.Text.Json.Serialization;

namespace DepartureViewer.Model;

public record Agency(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("operator")] string Operator
);
