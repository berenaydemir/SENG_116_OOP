using System;

namespace W05.Library;

public class MagazineCopy : LibraryCopy
{
    public int Issue { get; }

    internal MagazineCopy(string barcode, string title, int issue) : base(barcode, title)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(issue);
        Issue = issue;
    }
}
