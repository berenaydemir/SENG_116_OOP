namespace W05.Library;

public sealed class ReferenceCopy : LibraryCopy
{
    internal ReferenceCopy(string barcode, string title) : base(barcode, title) { }

    // broken until Week 6
    internal new bool TryBorrow(Member member, int today) => false;
}
