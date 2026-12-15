using System;

namespace CampusParking;

public abstract class PricingPolicy : IPricingPolicy
{
    public abstract string Name { get; }

    public decimal FeeFor(Vehicle vehicle, int minutes)
    {
        if (vehicle is null)
        {
            throw new ArgumentNullException(nameof(vehicle));
        }

        if (minutes < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minutes));
        }

        if (minutes <= Tariff.FreeMinutes)
        {
            return 0m;
        }

        decimal baseFee = Math.Min(BaseFee(minutes), Tariff.MaxFee);
        return Math.Round(baseFee * vehicle.FeeFactor, 2, MidpointRounding.AwayFromZero);
    }

    protected abstract decimal BaseFee(int minutes);
}
