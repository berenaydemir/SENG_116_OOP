namespace CampusParking;

public class Car : Vehicle
{
    public Car(string plate, string owner) : base(plate, owner)
    {
    }

    protected override string? KindTag => "car";
}
