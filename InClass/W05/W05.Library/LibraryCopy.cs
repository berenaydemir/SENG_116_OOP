using System;

namespace W05.Library;

public class LibraryCopy
{
    public string Barcode { get; }
    public string Title { get; }
    public Member? Borrower { get; private set; }
    public int DueDay { get; private set; }
    public bool IsOnLoan => Borrower != null;

    internal LibraryCopy(string barcode, string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(barcode);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        Barcode = barcode;
        Title = title;
    }

    internal bool TryBorrow(Member member, int today)
    {
        ArgumentNullException.ThrowIfNull(member);
        if (IsOnLoan) return false;
        Borrower = member;
        DueDay = today + 7;
        return true;
    }

    public string Describe() => IsOnLoan
        ? $"{Barcode} \"{Title}\": on loan to {Borrower!.Name}, due on day {DueDay}"
        : $"{Barcode} \"{Title}\": on the shelf";
}
