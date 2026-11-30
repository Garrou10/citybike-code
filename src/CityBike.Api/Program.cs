using CityBike.Api;
using CityBike.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<InMemoryBikeRepository>();
builder.Services.AddSingleton<IBikeRepository>(sp => sp.GetRequiredService<InMemoryBikeRepository>());
builder.Services.AddSingleton<IUnlockClient, AlwaysOkUnlockClient>();
builder.Services.AddTransient<BookingService>();

var app = builder.Build();

app.MapGet("/api/bikes", (InMemoryBikeRepository repo) => Results.Ok(repo.GetAll()));

app.MapPost("/api/bookings", (BookingRequest request, BookingService bookingService, InMemoryBikeRepository repo) =>
{
    var result = bookingService.Book(request.BikeId);

    if (result == BookingResult.Unlocked)
    {
        repo.MarkBooked(request.BikeId);
        return Results.Created($"/api/bookings/{request.BikeId}", new { bikeId = request.BikeId, status = "Unlocked" });
    }

    return result switch
    {
        BookingResult.BikeNotFound => Results.NotFound(new { error = "BikeNotFound" }),
        BookingResult.BikeNotAvailable => Results.BadRequest(new { error = "BikeNotAvailable" }),
        BookingResult.BatteryTooLow => Results.BadRequest(new { error = "BatteryTooLow" }),
        _ => Results.StatusCode(502)
    };
});

app.Run();

public record BookingRequest(int BikeId);

public class AlwaysOkUnlockClient : IUnlockClient
{
    public bool Unlock(int bikeId) => true;
}

public partial class Program { }