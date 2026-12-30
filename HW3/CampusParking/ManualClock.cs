using System;

namespace CampusParking;

public sealed class ManualClock : IClock
{
    public int Minute { get; private set; }

    public void AdvanceTo(int minutes)
    {
        if (minutes < Minute)
        {
            throw new ArgumentOutOfRangeException(nameof(minutes), "Clock cannot move backwards.");
        }

        Minute = minutes;
    }
}
