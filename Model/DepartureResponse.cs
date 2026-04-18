namespace DepartureViewer.Model;

using System.Text.Json.Serialization;

public record DepartureResponse(
    [property: JsonPropertyName("timestamp")] DateTime Timestamp,
    [property: JsonPropertyName("stops")] List<Stop> Stops,
    [property: JsonPropertyName("departures")] List<Departure> Departures
);
