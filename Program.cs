using DepartureViewer.Client;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddHttpClient<TrafikLabClient>(client =>
{
    client.BaseAddress = new Uri("https://realtime-api.trafiklab.se/v1/");
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/departure", async (TrafikLabClient client, CancellationToken ct) =>
{
    var departureResponse = await client.Execute(ct);

    return departureResponse is null ? Results.NotFound() : Results.Ok(departureResponse);

})
.WithName("GetDeparture");

app.Run();
