namespace W06.Library;

public sealed class BookCopy : LibraryCopy
{
    internal BookCopy(string barcode, string title) : base(barcode, title) { }
    public override decimal LateFeePerDay => 1.00m;
}

