namespace CampusParking;

public sealed class Motorcycle : Vehicle
{
    public Motorcycle(string plate, string owner) : base(plate, owner)
    {
    }

    protected override string? KindTag => "motorcycle";
    public override decimal FeeFactor => 0.60m;
}
