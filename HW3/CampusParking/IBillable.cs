namespace CampusParking;

public interface IBillable
{
    /// <summary>One line about the item, for people. Never null or empty.</summary>
    string Describe();

    /// <summary>The amount to pay in TL. Never negative;
    /// reading it changes nothing.</summary>
    decimal Amount { get; }
}
