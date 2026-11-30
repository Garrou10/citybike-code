using CityBike.Core;

namespace CityBike.Api;

public class InMemoryBikeRepository : IBikeRepository
{
    private readonly Dictionary<int, Bike> _bikes = new()
    {
        [1] = new Bike(1, "Available", 82),
        [2] = new Bike(2, "Booked", 64),
        [3] = new Bike(3, "Available", 9)
    };

    public IEnumerable<Bike> GetAll() => _bikes.Values;

    public Bike? GetById(int id) => _bikes.GetValueOrDefault(id);

    public void MarkBooked(int id)
    {
        if (_bikes.TryGetValue(id, out var bike))
        {
            _bikes[id] = bike with { Status = "Booked" };
        }
    }
}