using System.Reflection;
using Xunit;

namespace CampusParking.Tests;

// HW2 Part A (Week 5): kinds of vehicles - inheritance and constructor chaining.
public class HW2PartATests
{
    [Fact]
    public void A00_HW2Card_IsWritten()
    {
        Assert.True(HW2ParameterCard.IsValidNumber(out string problem), problem);
        string path = HW2ParameterCard.Write();
        Assert.True(File.Exists(path), $"{HW2ParameterCard.FileName} was not written.");
    }

    [Fact]
    public void Car_IsAVehicle_AndStoresPlateAndOwner()
    {
        var car = new Car("06 ABC 123", "Ada");
        Assert.IsAssignableFrom<Vehicle>(car);
        Assert.Equal(Vehicle.NormalizePlate("06 ABC 123"), car.Plate);
        Assert.Equal("Ada", car.Owner);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Car_UsesTheValidationOfVehicle(string plate)
    {
        Assert.Throws<ArgumentException>(() => new Car(plate, "Ada"));
    }

    [Fact]
    public void Car_StoresTheNormalizedPlate()
    {
        var car = new Car(" 06 abc 123 ", " Ada ");
        Assert.Equal(Vehicle.NormalizePlate(" 06 abc 123 "), car.Plate);
        Assert.Equal("Ada", car.Owner);
    }

    [Fact]
    public void Motorcycle_IsAVehicle_AndStoresPlateAndOwner()
    {
        var motorcycle = new Motorcycle("34 xy 99", "Bora");
        Assert.IsAssignableFrom<Vehicle>(motorcycle);
        Assert.False(typeof(Car).IsAssignableFrom(motorcycle.GetType()), "A motorcycle is not a car.");
        Assert.Equal(Vehicle.NormalizePlate("34 xy 99"), motorcycle.Plate);
        Assert.Equal("Bora", motorcycle.Owner);
        Assert.Throws<ArgumentException>(() => new Motorcycle("34 XY 99", " "));
    }

    [Fact]
    public void ElectricCar_IsACar_AndStoresItsBattery()
    {
        var electric = new ElectricCar("06 EV 2024", "Cem", 60);
        Assert.IsAssignableFrom<Car>(electric);
        Assert.IsAssignableFrom<Vehicle>(electric);
        Assert.Equal(Vehicle.NormalizePlate("06 EV 2024"), electric.Plate);
        Assert.Equal("Cem", electric.Owner);
        Assert.Equal(60, electric.BatteryKWh);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(9)]
    [InlineData(151)]
    public void ElectricCar_RejectsABatteryOutsideTheLimits(int battery)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ElectricCar("06 EV 2024", "Cem", battery));
    }

    [Theory]
    [InlineData(10)]
    [InlineData(150)]
    public void ElectricCar_AcceptsTheLimits(int battery)
    {
        Assert.Equal(10, ElectricCar.MinBatteryKWh);
        Assert.Equal(150, ElectricCar.MaxBatteryKWh);
        Assert.Equal(battery, new ElectricCar("06 EV 2024", "Cem", battery).BatteryKWh);
    }

    [Fact]
    public void ElectricCar_ChecksThePlateBeforeTheBattery()
    {
        // Both values are wrong. The base constructor runs first, so the plate is reported.
        Assert.Throws<ArgumentException>(() => new ElectricCar(" ", "Cem", 5));
    }

    [Fact]
    public void Garage_AcceptsEveryKindOfVehicle()
    {
        var garage = new Garage("North Gate", 3);
        var car = new Car("06 ABC 123", "Ada");
        var motorcycle = new Motorcycle("34 XY 99", "Bora");
        var electric = new ElectricCar("06 EV 2024", "Cem", 60);
        Ticket? t1 = garage.Enter(car, 0);
        Ticket? t2 = garage.Enter(motorcycle, 5);
        Ticket? t3 = garage.Enter(electric, 10);
        Assert.NotNull(t1);
        Assert.NotNull(t2);
        Assert.NotNull(t3);
        Assert.Same(motorcycle, t2!.Vehicle);
        Assert.Same(electric, garage.FindSpotOf("06 ev 2024")!.Occupant);
        Assert.Equal(0, garage.FreeSpotCount());
        Assert.Null(garage.Enter(new Vehicle("34 XY 99", "Someone"), 20));
    }

    [Fact]
    public void Design_ClassHierarchy()
    {
        Assert.Equal(typeof(Vehicle), typeof(Car).BaseType);
        Assert.Equal(typeof(Vehicle), typeof(Motorcycle).BaseType);
        Assert.Equal(typeof(Car), typeof(ElectricCar).BaseType);
        Assert.False(typeof(Vehicle).IsSealed, "Vehicle must not be sealed: other classes derive from it.");
        Assert.False(typeof(Car).IsSealed, "Car must not be sealed: ElectricCar derives from it.");
        Assert.True(typeof(Motorcycle).IsSealed, "Motorcycle should be sealed: nobody derives from it.");
        Assert.True(typeof(ElectricCar).IsSealed, "ElectricCar should be sealed: nobody derives from it.");
    }

    [Fact]
    public void Design_NoPublicFieldsOrSetters()
    {
        foreach (Type type in new[] { typeof(Car), typeof(Motorcycle), typeof(ElectricCar) })
        {
            foreach (FieldInfo field in type.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                Assert.Fail($"{type.Name}.{field.Name} is a public field.");
            }
            foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                Assert.True(property.SetMethod == null || !property.SetMethod.IsPublic,
                    $"{type.Name}.{property.Name} has a public setter.");
            }
        }
    }
}
