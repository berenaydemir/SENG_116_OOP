using System;
using System.Globalization;

namespace CampusParking;

public sealed class Gate
{
    public const int ClosingMinute = 780;

    private readonly Garage _garage;
    private readonly IClock _clock;
    private readonly IDisplay _display;

    public Gate(Garage garage, IClock clock, IDisplay display)
    {
        _garage = garage ?? throw new ArgumentNullException(nameof(garage));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _display = display ?? throw new ArgumentNullException(nameof(display));
    }

    public Ticket? Enter(Vehicle vehicle)
    {
        if (vehicle is null)
        {
            throw new ArgumentNullException(nameof(vehicle));
        }

        int minute = _clock.Minute;
        if (minute >= ClosingMinute)
        {
            _display.Show($"gate closed - {vehicle.Plate}");
            return null;
        }

        Ticket? ticket = _garage.Enter(vehicle, minute);
        if (ticket is null)
        {
            _display.Show($"no entry - {vehicle.Plate}");
            return null;
        }

        _display.Show($"welcome, spot {ticket.Spot.Number} - {vehicle.Plate}");
        return ticket;
    }

    public decimal Exit(Ticket ticket)
    {
        if (ticket is null)
        {
            throw new ArgumentNullException(nameof(ticket));
        }

        int minute = _clock.Minute;
        decimal fee = _garage.Exit(ticket, minute);

        string formattedFee = fee.ToString("0.00", CultureInfo.InvariantCulture);
        _display.Show($"goodbye, {formattedFee} TL - {ticket.Vehicle.Plate}");
        return fee;
    }
}
