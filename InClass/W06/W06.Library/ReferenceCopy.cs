namespace W06.Library;

public sealed class ReferenceCopy : LibraryCopy
{
    internal ReferenceCopy(string barcode, string title) : base(barcode, title) { }
    public override decimal LateFeePerDay => 0m;
    internal override bool TryBorrow(Member member, int today) => false;
}
