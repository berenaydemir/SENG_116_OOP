using System;
using System.Collections.Generic;
using System.Linq;

namespace W05.Library;

public class Library
{
    public string Name { get; }
    private readonly List<LibraryCopy> _copies = new();
    private int _nextBarcode = 1;

    public IReadOnlyList<LibraryCopy> Copies => _copies;

    public Library(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }

    private string NextBarcode() => $"B-{_nextBarcode++:0000}";

    public LibraryCopy AddCopy(string title)
    {
        var copy = new LibraryCopy(NextBarcode(), title);
        _copies.Add(copy);
        return copy;
    }

    public MagazineCopy AddMagazine(string title, int issue)
    {
        var mag = new MagazineCopy(NextBarcode(), title, issue);
        _copies.Add(mag);
        return mag;
    }

    public ReferenceCopy AddReference(string title)
    {
        var refCopy = new ReferenceCopy(NextBarcode(), title);
        _copies.Add(refCopy);
        return refCopy;
    }

    public int LoanCount() => _copies.Count(c => c.IsOnLoan);

    public bool TryLend(LibraryCopy copy, Member member, int today)
    {
        ArgumentNullException.ThrowIfNull(copy);
        if (!_copies.Contains(copy)) return false;
        return copy.TryBorrow(member, today);
    }
}
