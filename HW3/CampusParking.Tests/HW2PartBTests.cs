using System.Reflection;
using Xunit;

namespace CampusParking.Tests;

// HW2 Part B (Week 6): polymorphism - virtual and override, dynamic dispatch.
public class HW2PartBTests
{
    private static string Plain(string plate, string owner) => new Vehicle(plate, owner).Describe();

    private static decimal Expected(int minutes, decimal factor) =>
        Math.Round(Tariff.FeeFor(minutes) * factor, 2, MidpointRounding.AwayFromZero);

    // A kind of vehicle that the library has never seen: it exists only in this test file.
    private sealed class TestTruck : Vehicle
    {
        public TestTruck(string plate, string owner) : base(plate, owner) { }
        protected override string? KindTag => "truck";
        public override decimal FeeFactor => 2m;
    }

    private static Vehicle Make(string kind) => kind switch
    {
        "vehicle" => new Vehicle("06 ABC 123", "Ada"),
        "car" => new Car("06 ABC 123", "Ada"),
        "motorcycle" => new Motorcycle("06 ABC 123", "Ada"),
        "electric" => new ElectricCar("06 ABC 123", "Ada", 60),
        _ => throw new ArgumentException(kind),
    };

    [Fact]
    public void Describe_Car_AddsItsKind()
    {
        Assert.Equal(HW2ParameterCard.WithKind(Plain("06 ABC 123", "Ada"), "car"),
                     new Car("06 ABC 123", "Ada").Describe());
    }

    [Fact]
    public void Describe_Motorcycle_AddsItsKind()
    {
        Assert.Equal(HW2ParameterCard.WithKind(Plain("34 XY 99", "Bora"), "motorcycle"),
                     new Motorcycle("34 XY 99", "Bora").Describe());
    }

    [Fact]
    public void Describe_ElectricCar_AddsItsKindAndBattery()
    {
        Assert.Equal(HW2ParameterCard.WithKind(Plain("06 EV 2024", "Cem"), "electric car, 75 kWh"),
                     new ElectricCar("06 EV 2024", "Cem", 75).Describe());
    }

    [Fact]
    public void Describe_ThroughAVehicleReference_StillShowsTheKind()
    {
        Vehicle vehicle = new Motorcycle("34 XY 99", "Bora");
        Assert.Equal(HW2ParameterCard.WithKind(Plain("34 XY 99", "Bora"), "motorcycle"), vehicle.Describe());
    }

    [Fact]
    public void Describe_KindUnknownToTheLibrary_UsesItsOwnTag()
    {
        Vehicle truck = new TestTruck("35 TR 35", "Deniz");
        Assert.Equal(HW2ParameterCard.WithKind(Plain("35 TR 35", "Deniz"), "truck"), truck.Describe());
    }

    [Theory]
    [InlineData("vehicle")]
    [InlineData("car")]
    [InlineData("motorcycle")]
    [InlineData("electric")]
    public void ToString_OfAVehicle_ReturnsDescribe(string kind)
    {
        object vehicle = Make(kind);
        Assert.Equal(((Vehicle)vehicle).Describe(), vehicle.ToString());
    }

    [Fact]
    public void ToString_OfSpotAndGarage_ReturnsDescribe()
    {
        var garage = new Garage("North Gate", 2);
        garage.Enter(new Car("06 ABC 123", "Ada"), 0);
        object spot = garage.FindSpotOf("06 ABC 123")!;
        object g = garage;
        Assert.Equal(((ParkingSpot)spot).Describe(), spot.ToString());
        Assert.Equal(garage.Describe(), g.ToString());
    }

    [Theory]
    [InlineData("vehicle")]
    [InlineData("car")]
    [InlineData("motorcycle")]
    [InlineData("electric")]
    public void FeeFactor_FollowsYourCard(string kind)
    {
        decimal expected = kind switch
        {
            "motorcycle" => HW2ParameterCard.MotorcycleFactor,
            "electric" => HW2ParameterCard.ElectricCarFactor,
            _ => 1m,
        };
        Assert.Equal(expected, Make(kind).FeeFactor);
    }

    [Theory]
    [InlineData(20)]
    [InlineData(45)]
    [InlineData(150)]
    [InlineData(900)]
    public void Exit_Motorcycle_PaysItsShareOfTheTariff(int minutes)
    {
        var garage = new Garage("North Gate", 2);
        Ticket ticket = garage.Enter(new Motorcycle("34 XY 99", "Bora"), 100)!;
        decimal fee = garage.Exit(ticket, 100 + minutes);
        Assert.Equal(Expected(minutes, HW2ParameterCard.MotorcycleFactor), fee);
        Assert.Equal(fee, ticket.Fee);
    }

    [Theory]
    [InlineData(61)]
    [InlineData(400)]
    public void Exit_ElectricCar_PaysItsShareOfTheTariff(int minutes)
    {
        var garage = new Garage("North Gate", 2);
        Ticket ticket = garage.Enter(new ElectricCar("06 EV 2024", "Cem", 60), 0)!;
        Assert.Equal(Expected(minutes, HW2ParameterCard.ElectricCarFactor), garage.Exit(ticket, minutes));
    }

    [Theory]
    [InlineData("vehicle")]
    [InlineData("car")]
    public void Exit_VehicleAndCar_PayTheFullTariff(string kind)
    {
        var garage = new Garage("North Gate", 2);
        Ticket ticket = garage.Enter(Make(kind), 0)!;
        Assert.Equal(Tariff.FeeFor(150), garage.Exit(ticket, 150));
    }

    [Fact]
    public void Exit_KindUnknownToTheLibrary_UsesItsOwnFactor()
    {
        var garage = new Garage("North Gate", 2);
        Ticket ticket = garage.Enter(new TestTruck("35 TR 35", "Deniz"), 0)!;
        Assert.Equal(Expected(150, 2m), garage.Exit(ticket, 150));
    }

    [Fact]
    public void Design_VehicleDeclaresTheVirtualMembers()
    {
        MethodInfo? factor = typeof(Vehicle).GetProperty("FeeFactor")?.GetMethod;
        Assert.True(factor != null && factor.IsPublic && factor.IsVirtual && !factor.IsFinal,
            "Vehicle.FeeFactor must be a public virtual property.");
        MethodInfo? tag = typeof(Vehicle).GetProperty("KindTag", BindingFlags.NonPublic | BindingFlags.Instance)?.GetMethod;
        Assert.True(tag != null && tag.IsFamily && tag.IsVirtual && !tag.IsFinal,
            "Vehicle.KindTag must be a protected virtual property.");
        MethodInfo toString = typeof(Vehicle).GetMethod("ToString", Type.EmptyTypes)!;
        Assert.True(toString.DeclaringType == typeof(Vehicle), "Vehicle must override ToString.");
    }

    [Fact]
    public void Design_KindsOverrideAndDoNotHide()
    {
        AssertOverrides(typeof(Car), "KindTag", nonPublic: true);
        AssertOverrides(typeof(Motorcycle), "KindTag", nonPublic: true);
        AssertOverrides(typeof(ElectricCar), "KindTag", nonPublic: true);
        AssertOverrides(typeof(Motorcycle), "FeeFactor", nonPublic: false);
        AssertOverrides(typeof(ElectricCar), "FeeFactor", nonPublic: false);
    }

    private static void AssertOverrides(Type type, string name, bool nonPublic)
    {
        BindingFlags flags = BindingFlags.Instance | BindingFlags.DeclaredOnly |
                             (nonPublic ? BindingFlags.NonPublic : BindingFlags.Public);
        MethodInfo? getter = type.GetProperty(name, flags)?.GetMethod;
        Assert.True(getter != null, $"{type.Name} must declare its own {name}.");
        Assert.True(getter!.GetBaseDefinition().DeclaringType == typeof(Vehicle),
            $"{type.Name}.{name} must override the member of Vehicle (write override, not new).");
    }
}
