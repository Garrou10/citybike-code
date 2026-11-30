using System.Net;
using System.Net.Http.Json;
using CityBike.Core;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CityBike.IntegrationTests;

public class BookingApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public BookingApiTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetBikes_ReturnsOkWithSeededBikes()
    {
        
        HttpClient client = _factory.CreateClient();

        
        HttpResponseMessage response = await client.GetAsync("/api/bikes");

      
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var bikes = await response.Content.ReadFromJsonAsync<List<Bike>>();
        Assert.NotNull(bikes);
        Assert.Equal(3, bikes.Count);
    }

    [Fact]
    public async Task PostBooking_ValidBike_ReturnsCreatedAndUpdatesBikeStatus()
    {
        
        using var isolatedFactory = new WebApplicationFactory<Program>();
        HttpClient client = isolatedFactory.CreateClient();

        
        HttpResponseMessage response = await client.PostAsJsonAsync("/api/bookings", new { bikeId = 1 });

        
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var bikes = await client.GetFromJsonAsync<List<Bike>>("/api/bikes");
        Assert.Contains(bikes!, b => b.Id == 1 && b.Status == "Booked");
    }

    [Fact]
    public async Task PostBooking_UnknownBike_ReturnsNotFound()
    {
        
        HttpClient client = _factory.CreateClient();

       
        HttpResponseMessage response = await client.PostAsJsonAsync("/api/bookings", new { bikeId = 99 });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostBooking_LowBatteryBike_ReturnsBadRequest()
    {
       
        HttpClient client = _factory.CreateClient();

       
        HttpResponseMessage response = await client.PostAsJsonAsync("/api/bookings", new { bikeId = 3 });

        
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}