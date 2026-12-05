namespace CityBike.Core;

public class TripLogger
{
    public string LastMessage { get; private set; } = "";

    public string Describe(string? customerName, int seconds)
    {
        ArgumentNullException.ThrowIfNull(customerName);
        string name = customerName.Trim();
        LastMessage = $"{name} cyklade i {seconds} sekunder";
        return LastMessage;
    }

    public int ParseSeconds(string text)
    {
        return int.TryParse(text, out int seconds) ? seconds : 0;
    }

    public void Fail()
    {
        throw new InvalidOperationException("Något gick fel");
    }
}