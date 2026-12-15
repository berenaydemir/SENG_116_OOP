using System;

namespace W06.Library;

public abstract class LibraryCopy
{
    public string Barcode { get; }
    public string Title { get; }
    public Member? Borrower { get; private set; }
    public int DueDay { get; private set; }
    public bool IsOnLoan => Borrower != null;

    protected LibraryCopy(string barcode, string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(barcode);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        Barcode = barcode;
        Title = title;
    }

    internal virtual bool TryBorrow(Member member, int today)
    {
        ArgumentNullException.ThrowIfNull(member);
        if (IsOnLoan) return false;
        Borrower = member;
        DueDay = today + 7;
        return true;
    }

    public abstract decimal LateFeePerDay { get; }

    public decimal LateFee(int daysLate) => daysLate <= 0 ? 0m : daysLate * LateFeePerDay;

    public virtual string Describe() => IsOnLoan
        ? $"{Barcode} \"{Title}\": on loan to {Borrower!.Name}, due on day {DueDay}"
        : $"{Barcode} \"{Title}\": on the shelf";

    public override string ToString() => Describe();
}

