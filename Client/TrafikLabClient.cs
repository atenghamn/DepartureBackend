using DepartureViewer.Model;

namespace DepartureViewer.Client;

public class TrafikLabClient(HttpClient client, IConfiguration config)
{
    public async Task<DepartureResponse> Execute(CancellationToken ct)
    {
        var apiKey = config["TrafikLab:ApiKey"];
        return await client.GetFromJsonAsync<DepartureResponse>($"departures/740012207?key={apiKey}", ct);
    }
}
