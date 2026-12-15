using System;

namespace W06.Library;

public class MagazineCopy : LibraryCopy
{
    public int Issue { get; }

    internal MagazineCopy(string barcode, string title, int issue) : base(barcode, title)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(issue);
        Issue = issue;
    }

    public override decimal LateFeePerDay => 0.50m;
    public override string Describe() => $"{base.Describe()}, issue {Issue}";
}
