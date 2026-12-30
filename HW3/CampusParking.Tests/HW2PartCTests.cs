using System.Reflection;
using Xunit;

namespace CampusParking.Tests;

// HW2 Part C (Week 8): pricing behind an interface and an abstract class.
public class HW2PartCTests
{
    private static decimal ExpectedStandard(int minutes, decimal factor) =>
        Math.Round(Tariff.FeeFor(minutes) * factor, 2, MidpointRounding.AwayFromZero);

    private static decimal ExpectedFlat(int minutes, decimal factor) =>
        minutes <= Tariff.FreeMinutes
            ? 0m
            : Math.Round(Math.Min(HW2ParameterCard.FlatFee, Tariff.MaxFee) * factor, 2, MidpointRounding.AwayFromZero);

    private static Vehicle Make(string kind) => kind switch
    {
        "vehicle" => new Vehicle("06 ABC 123", "Ada"),
        "car" => new Car("06 ABC 123", "Ada"),
        "motorcycle" => new Motorcycle("06 ABC 123", "Ada"),
        "electric" => new ElectricCar("06 ABC 123", "Ada", 60),
        _ => throw new ArgumentException(kind),
    };

    private static decimal FactorOf(string kind) => kind switch
    {
        "motorcycle" => HW2ParameterCard.MotorcycleFactor,
        "electric" => HW2ParameterCard.ElectricCarFactor,
        _ => 1m,
    };

    // A pricing policy that exists only in this test file. It records how the garage uses it.
    private sealed class RecordingPolicy : IPricingPolicy
    {
        public int Calls { get; private set; }
        public Vehicle? LastVehicle { get; private set; }
        public int LastMinutes { get; private set; }
        public string Name => "recording";

        public decimal FeeFor(Vehicle vehicle, int minutes)
        {
            Calls++;
            LastVehicle = vehicle;
            LastMinutes = minutes;
            return 7.25m;
        }
    }

    [Fact]
    public void Design_IPricingPolicy_IsAnInterface()
    {
        Type type = typeof(IPricingPolicy);
        Assert.True(type.IsInterface, "IPricingPolicy must be an interface.");
        Assert.NotNull(type.GetProperty("Name"));
        MethodInfo? feeFor = type.GetMethod("FeeFor", new[] { typeof(Vehicle), typeof(int) });
        Assert.True(feeFor != null && feeFor.ReturnType == typeof(decimal),
            "IPricingPolicy must declare decimal FeeFor(Vehicle vehicle, int minutes).");
    }

    [Fact]
    public void Design_PricingPolicy_IsAnAbstractClassThatImplementsTheInterface()
    {
        Type type = typeof(PricingPolicy);
        Assert.True(type.IsClass && type.IsAbstract, "PricingPolicy must be an abstract class.");
        Assert.True(typeof(IPricingPolicy).IsAssignableFrom(type), "PricingPolicy must implement IPricingPolicy.");
        MethodInfo? baseFee = type.GetMethod("BaseFee", BindingFlags.NonPublic | BindingFlags.Instance, new[] { typeof(int) });
        Assert.True(baseFee != null && baseFee.IsAbstract && baseFee.IsFamily && baseFee.ReturnType == typeof(decimal),
            "PricingPolicy must declare protected abstract decimal BaseFee(int minutes).");
        MethodInfo feeFor = type.GetMethod("FeeFor", new[] { typeof(Vehicle), typeof(int) })!;
        Assert.False(feeFor.IsVirtual && !feeFor.IsFinal,
            "PricingPolicy.FeeFor applies the rules for every policy; it must not be virtual.");
    }

    [Fact]
    public void Design_TwoSealedPolicies()
    {
        foreach (Type type in new[] { typeof(StandardPricing), typeof(FlatPricing) })
        {
            Assert.True(type.BaseType == typeof(PricingPolicy), $"{type.Name} must derive from PricingPolicy.");
            Assert.True(type.IsSealed, $"{type.Name} should be sealed.");
        }
    }

    [Fact]
    public void Design_GarageDependsOnTheInterface()
    {
        Assert.NotNull(typeof(Garage).GetConstructor(new[] { typeof(string), typeof(int), typeof(IPricingPolicy) }));
        PropertyInfo? pricing = typeof(Garage).GetProperty("Pricing");
        Assert.True(pricing != null && pricing.PropertyType == typeof(IPricingPolicy) &&
                    (pricing.SetMethod == null || !pricing.SetMethod.IsPublic),
            "Garage must have a read-only property IPricingPolicy Pricing.");
        foreach (FieldInfo field in typeof(Garage).GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public))
        {
            Assert.False(typeof(PricingPolicy).IsAssignableFrom(field.FieldType),
                $"Garage.{field.Name} has the type {field.FieldType.Name}; the garage must depend on IPricingPolicy only.");
        }
    }

    [Fact]
    public void Policies_HaveTheirNames()
    {
        Assert.Equal("standard", new StandardPricing().Name);
        Assert.Equal("flat", new FlatPricing().Name);
    }

    [Theory]
    [InlineData("vehicle", 0)]
    [InlineData("vehicle", 31)]
    [InlineData("car", 150)]
    [InlineData("car", 900)]
    [InlineData("motorcycle", 61)]
    [InlineData("motorcycle", 600)]
    [InlineData("electric", 45)]
    [InlineData("electric", 240)]
    public void StandardPricing_IsTheTariffTimesTheFactor(string kind, int minutes)
    {
        IPricingPolicy policy = new StandardPricing();
        Assert.Equal(ExpectedStandard(minutes, FactorOf(kind)), policy.FeeFor(Make(kind), minutes));
    }

    [Theory]
    [InlineData("car", 10)]
    [InlineData("car", 31)]
    [InlineData("car", 900)]
    [InlineData("motorcycle", 200)]
    [InlineData("electric", 200)]
    public void FlatPricing_IsTheFlatFeeTimesTheFactor(string kind, int minutes)
    {
        IPricingPolicy policy = new FlatPricing();
        Assert.Equal(HW2ParameterCard.FlatFee, FlatPricing.FlatFee);
        Assert.Equal(ExpectedFlat(minutes, FactorOf(kind)), policy.FeeFor(Make(kind), minutes));
    }

    [Theory]
    [InlineData("standard")]
    [InlineData("flat")]
    public void Policies_RejectANegativeStayAndAMissingVehicle(string name)
    {
        IPricingPolicy policy = name == "standard" ? new StandardPricing() : new FlatPricing();
        Assert.Throws<ArgumentOutOfRangeException>(() => policy.FeeFor(new Car("06 ABC 123", "Ada"), -1));
        Assert.Throws<ArgumentNullException>(() => policy.FeeFor(null!, 60));
    }

    [Fact]
    public void Garage_WithoutAPolicy_UsesStandardPricing()
    {
        var garage = new Garage("North Gate", 2);
        Assert.IsType<StandardPricing>(garage.Pricing);
    }

    [Fact]
    public void Garage_RejectsAMissingPolicy()
    {
        Assert.Throws<ArgumentNullException>(() => new Garage("North Gate", 2, null!));
    }

    [Fact]
    public void Garage_WithFlatPricing_ChargesTheFlatFee()
    {
        var garage = new Garage("Library", 2, new FlatPricing());
        Ticket ticket = garage.Enter(new Motorcycle("34 XY 99", "Bora"), 0)!;
        Assert.Equal(ExpectedFlat(500, HW2ParameterCard.MotorcycleFactor), garage.Exit(ticket, 500));
    }

    [Fact]
    public void Garage_AsksItsPolicy_WithTheVehicleAndTheStay()
    {
        var policy = new RecordingPolicy();
        var garage = new Garage("Test", 2, policy);
        var car = new Car("06 ABC 123", "Ada");
        Ticket ticket = garage.Enter(car, 15)!;
        decimal fee = garage.Exit(ticket, 100);
        Assert.Equal(7.25m, fee);
        Assert.Equal(7.25m, ticket.Fee);
        Assert.Equal(1, policy.Calls);
        Assert.Same(car, policy.LastVehicle);
        Assert.Equal(85, policy.LastMinutes);
        Assert.Same(policy, garage.Pricing);
    }

    [Fact]
    public void Garage_DoesNotAskItsPolicy_WhenTheExitIsRefused()
    {
        var policy = new RecordingPolicy();
        var garage = new Garage("Test", 2, policy);
        var other = new Garage("Other", 2, policy);
        Ticket ticket = garage.Enter(new Car("06 ABC 123", "Ada"), 0)!;
        Assert.Throws<ArgumentException>(() => other.Exit(ticket, 50));
        Assert.Throws<ArgumentOutOfRangeException>(() => garage.Exit(ticket, -5));
        garage.Exit(ticket, 50);
        Assert.Throws<InvalidOperationException>(() => garage.Exit(ticket, 60));
        Assert.Equal(1, policy.Calls);
    }

    [Fact]
    public void Garage_EachGarageKeepsItsOwnPolicy()
    {
        var standard = new Garage("North Gate", 1);
        var flat = new Garage("Library", 1, new FlatPricing());
        Ticket t1 = standard.Enter(new Car("06 ABC 123", "Ada"), 0)!;
        Ticket t2 = flat.Enter(new Car("06 ABC 123", "Ada"), 0)!;
        Assert.Equal(ExpectedStandard(400, 1m), standard.Exit(t1, 400));
        Assert.Equal(ExpectedFlat(400, 1m), flat.Exit(t2, 400));
    }
}
