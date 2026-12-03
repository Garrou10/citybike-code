using System.Globalization;

namespace CityBike.Core;

public class ReceiptHelper
{
    public string Make(string? customerName, int durationSeconds, int bikeId, int customerType, string? email, bool sendEmail)
    {
        string receipt = string.IsNullOrEmpty(customerName)
            ? "Hej!\n"
            : $"Hej {customerName}!\n";

        receipt += $"Kvitto för cykel {bikeId}\n";

        int startedMinutes = durationSeconds / 60;
        if (durationSeconds % 60 != 0)
        {
            startedMinutes++;
        }

        decimal basePrice = 10 + startedMinutes * 2.5m;
        if (basePrice > 250)
        {
            basePrice = 250;
        }

        receipt += $"Tid: {startedMinutes} påbörjade minuter\n";
        receipt += $"Pris före rabatt: {basePrice.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',')} kr\n";

        decimal discount = 0;
        if (customerType == 1)
        {
            discount = basePrice * 0.1m;
        }
        else if (customerType == 2)
        {
            discount = basePrice * 0.2m;
        }
        else if (customerType == 3)
        {
            discount = basePrice * 0.5m;
        }

        if (discount > 0)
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