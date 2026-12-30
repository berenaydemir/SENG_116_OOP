using System;
using System.Collections.Generic;

namespace CampusParking;

public sealed class ByAmountDescending : IComparer<IBillable>
{
    public int Compare(IBillable? x, IBillable? y)
    {
        if (ReferenceEquals(x, y))
        {
            return 0;
        }

        if (x is null)
        {
            return -1;
        }

        if (y is null)
        {
            return 1;
        }

        int amountCompare = y.Amount.CompareTo(x.Amount);
        if (amountCompare != 0)
        {
            return amountCompare;
        }

        return string.Compare(x.Describe(), y.Describe(), StringComparison.Ordinal);
    }
}
