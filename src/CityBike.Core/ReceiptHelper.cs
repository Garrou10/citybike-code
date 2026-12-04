using System.Globalization;
using System.Text;

namespace CityBike.Core;

public class ReceiptHelper
{
    private const int SecondsPerMinute = 60;
    private const decimal StartFee = 10m;
    private const decimal PricePerMinute = 2.5m;
    private const decimal MaxPrice = 250m;

    private const int CustomerTypeStudent = 1;
    private const int CustomerTypeSenior = 2;
    private const int CustomerTypeStaff = 3;

    private const decimal StudentDiscountRate = 0.1m;
    private const decimal SeniorDiscountRate = 0.2m;
    private const decimal StaffDiscountRate = 0.5m;

    public string Make(string? customerName, int durationSeconds, int bikeId, int customerType, string? email, bool sendEmail)
    {
        int startedMinutes = CalculateStartedMinutes(durationSeconds);
        decimal basePrice = CalculateBasePrice(startedMinutes);
        decimal discount = CalculateDiscount(basePrice, customerType);
        decimal finalPrice = basePrice - discount;

        var receipt = new StringBuilder();
        receipt.Append(FormatGreeting(customerName));
        receipt.Append($"Kvitto för cykel {bikeId}\n");
        receipt.Append($"Tid: {startedMinutes} påbörjade minuter\n");
        receipt.Append($"Pris före rabatt: {FormatAmount(basePrice)}\n");

        if (discount > 0m)
        {
            receipt.Append($"Rabatt: {FormatAmount(discount)}\n");
        }

        receipt.Append($"Att betala: {FormatAmount(finalPrice)}\n");

        if (sendEmail)
        {
            receipt.Append(FormatEmailStatus(email));
        }

        return receipt.ToString();
    }

    private static string FormatGreeting(string? customerName) =>
        string.IsNullOrEmpty(customerName)
            ? "Hej!\n"
            : $"Hej {customerName}!\n";

    private static int CalculateStartedMinutes(int durationSeconds)
    {
        int minutes = durationSeconds / SecondsPerMinute;
        return durationSeconds % SecondsPerMinute != 0 ? minutes + 1 : minutes;
    }

    private static decimal CalculateBasePrice(int startedMinutes)
    {
        decimal price = StartFee + startedMinutes * PricePerMinute;
        return price > MaxPrice ? MaxPrice : price;
    }

    private static decimal CalculateDiscount(decimal basePrice, int customerType) =>
        customerType switch
        {
            CustomerTypeStudent => basePrice * StudentDiscountRate,
            CustomerTypeSenior => basePrice * SeniorDiscountRate,
            CustomerTypeStaff => basePrice * StaffDiscountRate,
            _ => 0m
        };

    private static string FormatAmount(decimal amount) =>
        $"{amount.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',')} kr";

    private static string FormatEmailStatus(string? email) =>
        email != null && email.Contains('@')
            ? $"Skickas till {email}\n"
            : "Ingen giltig e-postadress, kvittot skickas inte\n";
}