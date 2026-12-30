using System;
using System.Globalization;

namespace CampusParking;

public class Ticket : IBillable, IReportLine, IComparable<Ticket>
{
    public int Number { get; }
    public Vehicle Vehicle { get; }
    public ParkingSpot Spot { get; }
    public int EntryMinute { get; }
    public bool IsOpen { get; private set; }
    public decimal Fee { get; private set; }

    internal Ticket(int number, Vehicle vehicle, ParkingSpot spot, int entryMinute)
    {
        if (number < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(number), "Ticket number must be positive.");
        }

        if (entryMinute < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(entryMinute), "Entry minute cannot be negative.");
        }

        Number = number;
        Vehicle = vehicle ?? throw new ArgumentNullException(nameof(vehicle));
        Spot = spot ?? throw new ArgumentNullException(nameof(spot));
        EntryMinute = entryMinute;
        IsOpen = true;
        Fee = 0m;
    }

    internal void Close(int exitMinute, decimal fee)
    {
        if (!IsOpen)
        {
            throw new InvalidOperationException("Ticket is already closed.");
        }

        if (exitMinute < EntryMinute)
        {
            throw new ArgumentOutOfRangeException(nameof(exitMinute), "Exit minute cannot be earlier than entry minute.");
        }

        Fee = fee;
        IsOpen = false;
    }

    public int CompareTo(Ticket? other)
    {
        if (other is null)
        {
            return 1;
        }

        int byMinute = EntryMinute.CompareTo(other.EntryMinute);
        if (byMinute != 0)
        {
            return byMinute;
        }

        return Number.CompareTo(other.Number);
    }

    public decimal Amount => Fee;

    public string Describe() =>
        $"{Vehicle.Plate} at spot {Spot.Number} (ticket {Number})";

    string IReportLine.Describe()
    {
        string amount = Amount.ToString("0.00", CultureInfo.InvariantCulture);
        return string.Join("#", "TICKET", Number, Vehicle.Plate, amount);
    }

    public override string ToString() => Describe();
}
