using System.Globalization;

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
        string receipt = string.IsNullOrEmpty(customerName)
            ? "Hej!\n"
            : $"Hej {customerName}!\n";

        receipt += $"Kvitto för cykel {bikeId}\n";

        int startedMinutes = durationSeconds / SecondsPerMinute;
        if (durationSeconds % SecondsPerMinute != 0)
        {
            startedMinutes++;
        }

        decimal basePrice = StartFee + startedMinutes * PricePerMinute;
        if (basePrice > MaxPrice)
        {
            basePrice = MaxPrice;
        }

        receipt += $"Tid: {startedMinutes} påbörjade minuter\n";
        receipt += $"Pris före rabatt: {basePrice.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',')} kr\n";

        decimal discount = 0m;
        if (customerType == CustomerTypeStudent)
        {
            discount = basePrice * StudentDiscountRate;
        }
        else if (customerType == CustomerTypeSenior)
        {
            discount = basePrice * SeniorDiscountRate;
        }
        else if (customerType == CustomerTypeStaff)
        {
            discount = basePrice * StaffDiscountRate;
        }

        if (discount > 0m)
        {
            receipt += $"Rabatt: {discount.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',')} kr\n";
        }

        decimal finalPrice = basePrice - discount;
        receipt += $"Att betala: {finalPrice.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',')} kr\n";

        if (sendEmail)
        {
            if (email != null && email.Contains("@"))
            {
                receipt += $"Skickas till {email}\n";
            }
            else
            {
                receipt += "Ingen giltig e-postadress, kvittot skickas inte\n";
            }
        }

        return receipt;
    }
}