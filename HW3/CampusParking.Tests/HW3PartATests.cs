// SENG 116 - HW3 Part A given tests, v1.0. Do not modify.

using System.Globalization;
using System.Reflection;

namespace CampusParking.Tests;

public class HW3PartATests
{
    // A billable item that your library has never seen.
    private sealed class CoffeeVoucher : IBillable
    {
        public string Describe() => "coffee voucher";
        public decimal Amount => 12.50m;
    }

    private static Ticket OpenTicket(Garage garage, string plate = "06 ABC 123", int minute = 10)
    {
        Ticket? ticket = garage.Enter(new Car(plate, "Ada"), minute);
        Assert.NotNull(ticket);
        return ticket;
    }

    [Fact]
    public void A00_HW3Card_IsWritten()
    {
        string number = StudentInfo.Number;
        Assert.True(number.Length >= 6 && number.All(char.IsAsciiDigit),
            "Write your student number, digits only, in CampusParking/StudentInfo.cs.");
        Assert.True(File.Exists(HW3ParameterCard.Write()));
    }

    // ----- Ticket -----

    [Fact]
    public void Ticket_Describe_FollowsYourCard()
    {
        Ticket ticket = OpenTicket(new Garage("North Gate", 2));
        Assert.Equal(HW3ParameterCard.TicketText(ticket), ticket.Describe());
    }

    [Fact]
    public void Ticket_ToString_ReturnsDescribe()
    {
        object ticket = OpenTicket(new Garage("North Gate", 2));
        Assert.Equal(((Ticket)ticket).Describe(), ticket.ToString());
    }

    [Fact]
    public void Ticket_Amount_IsItsFee()
    {
        var garage = new Garage("North Gate", 2);
        Ticket ticket = OpenTicket(garage);
        IBillable item = ticket;
        Assert.Equal(0m, item.Amount);
        decimal fee = garage.Exit(ticket, 510);
        Assert.True(fee > 0m);
        Assert.Equal(fee, item.Amount);
    }

    [Fact]
    public void Ticket_ReportLine_FollowsYourCard()
    {
        var garage = new Garage("North Gate", 2);
        Ticket ticket = OpenTicket(garage);
        string plate = ticket.Vehicle.Plate;
        IReportLine line = ticket;
        Assert.Equal(HW3ParameterCard.Line("TICKET", ticket.Number, plate, 0m), line.Describe());
        decimal fee = garage.Exit(ticket, 510);
        Assert.Equal(HW3ParameterCard.Line("TICKET", ticket.Number, plate, fee), line.Describe());
    }

    [Fact]
    public void Ticket_DescribesItselfDifferently_InItsTwoRoles()
    {
        Ticket ticket = OpenTicket(new Garage("North Gate", 2));
        Assert.Equal(ticket.Describe(), ((IBillable)ticket).Describe());
        Assert.NotEqual(ticket.Describe(), ((IReportLine)ticket).Describe());
    }

    // ----- BikeLocker -----

    [Fact]
    public void Locker_StoresItsData()
    {
        var locker = new BikeLocker(4, "  Ada ", 3);
        Assert.Equal(4, locker.Number);
        Assert.Equal("Ada", locker.Renter);
        Assert.Equal(3, locker.Months);
    }

    [Fact]
    public void Locker_RejectsInvalidArguments()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new BikeLocker(0, "Ada", 3));
        Assert.Throws<ArgumentException>(() => new BikeLocker(4, " ", 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => new BikeLocker(4, "Ada", 0));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(12)]
    public void Locker_Amount_IsMonthsTimesThePriceOfYourCard(int months)
    {
        Assert.Equal(HW3ParameterCard.LockerPrice, BikeLocker.PricePerMonth);
        IBillable item = new BikeLocker(4, "Ada", months);
        Assert.Equal(months * HW3ParameterCard.LockerPrice, item.Amount);
    }

    [Fact]
    public void Locker_DescribesItself_InBothRoles()
    {
        var locker = new BikeLocker(4, "Ada", 3);
        Assert.Equal("Locker 4: Ada, 3 month(s)", locker.Describe());
        Assert.Equal(locker.Describe(), locker.ToString());
        Assert.Equal(
            HW3ParameterCard.Line("LOCKER", 4, "Ada", 3 * HW3ParameterCard.LockerPrice),
            ((IReportLine)locker).Describe());
    }

    [Fact]
    public void ReportLine_HasADecimalPoint_OnATurkishComputer()
    {
        CultureInfo before = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");
            IReportLine line = new BikeLocker(4, "Ada", 1);
            Assert.Equal(
                HW3ParameterCard.Line("LOCKER", 4, "Ada", HW3ParameterCard.LockerPrice),
                line.Describe());
        }
        finally
        {
            CultureInfo.CurrentCulture = before;
        }
    }

    // ----- Statement -----

    [Fact]
    public void Statement_New_IsEmpty()
    {
        var statement = new Statement(" Ada ");
        Assert.Equal("Ada", statement.Customer);
        int count = statement.Count;
        Assert.Equal(0, count);
        Assert.Equal(0m, statement.Total());
    }

    [Fact]
    public void Statement_RejectsInvalidArguments()
    {
        Assert.Throws<ArgumentException>(() => new Statement(" "));
        Assert.Throws<ArgumentNullException>(() => new Statement("Ada").Add(null!));
    }

    [Fact]
    public void Statement_AddsUpItemsOfUnrelatedClasses()
    {
        var garage = new Garage("North Gate", 2);
        Ticket ticket = OpenTicket(garage);
        decimal fee = garage.Exit(ticket, 510);

        var statement = new Statement("Ada");
        statement.Add(ticket);
        statement.Add(new BikeLocker(4, "Ada", 2));
        statement.Add(new CoffeeVoucher());

        Assert.Equal(3, statement.Count);
        Assert.Equal(fee + 2 * HW3ParameterCard.LockerPrice + 12.50m, statement.Total());
    }

    [Fact]
    public void Statement_Total_FollowsATicketThatIsClosedLater()
    {
        var garage = new Garage("North Gate", 2);
        Ticket ticket = OpenTicket(garage);
        var statement = new Statement("Ada");
        statement.Add(ticket);
        Assert.Equal(0m, statement.Total());
        decimal fee = garage.Exit(ticket, 510);
        Assert.Equal(fee, statement.Total());
    }

    // ----- design checks -----

    [Fact]
    public void Design_TheTwoInterfaces_HaveExactlyTheirMembers()
    {
        Assert.True(typeof(IBillable).IsInterface, "IBillable must be an interface.");
        Assert.True(typeof(IReportLine).IsInterface, "IReportLine must be an interface.");
        Assert.Equal(new[] { "Describe", "get_Amount" }, MethodNames(typeof(IBillable)));
        Assert.Equal(new[] { "Describe" }, MethodNames(typeof(IReportLine)));
    }

    [Theory]
    [InlineData(typeof(Ticket))]
    [InlineData(typeof(BikeLocker))]
    public void Design_TheReportLine_IsImplementedExplicitly(Type type)
    {
        Assert.True(typeof(IBillable).IsAssignableFrom(type), $"{type.Name} must implement IBillable.");
        Assert.True(typeof(IReportLine).IsAssignableFrom(type), $"{type.Name} must implement IReportLine.");
        MethodInfo target = type.GetInterfaceMap(typeof(IReportLine)).TargetMethods[0];
        Assert.True(target.IsPrivate,
            $"{type.Name}: implement IReportLine.Describe explicitly (string IReportLine.Describe()).");
    }

    [Fact]
    public void Design_BikeLockerAndStatement_AreSealedAndProtectTheirState()
    {
        foreach (Type type in new[] { typeof(BikeLocker), typeof(Statement) })
        {
            Assert.True(type.IsSealed, $"{type.Name} must be sealed.");
            Assert.True(type.BaseType == typeof(object), $"{type.Name} must not have a base class.");
            Assert.True(type.GetFields().All(f => f.IsStatic && (f.IsLiteral || f.IsInitOnly)), $"{type.Name} has a public field.");
            Assert.True(type.GetProperties().All(p => p.SetMethod?.IsPublic != true),
                $"{type.Name} has a public setter.");
        }
    }

    private static string[] MethodNames(Type type) =>
        type.GetMethods().Select(m => m.Name).OrderBy(n => n, StringComparer.Ordinal).ToArray();
}
