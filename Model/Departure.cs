using System.Text.Json.Serialization;

namespace DepartureViewer.Model;


public record Departure(
    [property: JsonPropertyName("scheduled")] DateTime Scheduled,
    [property: JsonPropertyName("realtime")] DateTime Realtime,
    [property: JsonPropertyName("delay")] int Delay,
    [property: JsonPropertyName("canceled")] bool Canceled,
    [property: JsonPropertyName("route")] Route Route,
    [property: JsonPropertyName("trip")] Trip Trip,
    [property: JsonPropertyName("stop")] StopRef Stop,
    [property: JsonPropertyName("realtime_platform")] Platform RealtimePlatform,
    [property: JsonPropertyName("alerts")] List<object> Alerts
);
