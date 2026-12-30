using System;
using System.Globalization;

namespace CampusParking;

public sealed class BikeLocker : IBillable, IReportLine
{
    public const decimal PricePerMonth = 210m;

    private const string Separator = "#";

    public int Number { get; }
    public string Renter { get; }
    public int Months { get; }

    public BikeLocker(int number, string renter, int months)
    {
        if (number < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(number), "Locker number must be at least 1.");
        }

        if (months < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(months), "Months must be at least 1.");
        }

        if (string.IsNullOrWhiteSpace(renter))
        {
            throw new ArgumentException("Renter cannot be empty or whitespace.", nameof(renter));
        }

        Number = number;
        Renter = renter.Trim();
        Months = months;
    }

    public decimal Amount => Months * PricePerMonth;

public string Describe() => $"Locker {Number}: {Renter}, {Months} month(s)";

    string IReportLine.Describe()
    {
        string amount = Amount.ToString("0.00", CultureInfo.InvariantCulture);
        return string.Join(Separator, "LOCKER", Number, Renter, amount);
    }

    public override string ToString() => Describe();
}
