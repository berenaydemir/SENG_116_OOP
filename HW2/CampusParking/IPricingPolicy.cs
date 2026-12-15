namespace CampusParking;

public interface IPricingPolicy
{
    string Name { get; }
    decimal FeeFor(Vehicle vehicle, int minutes);
}
