// SENG 116 - HW3 Part B given tests, v1.0. Do not modify.

using System.Globalization;
using System.Reflection;

namespace CampusParking.Tests;

public class HW3PartBTests
{
    // A clock that a test can set to any minute.
    private sealed class FakeClock : IClock
    {
        public int Minute { get; set; }
    }

    // A display that remembers what it was asked to show.
    private sealed class RecordingDisplay : IDisplay
    {
        public List<string> Messages { get; } = new();
        public void Show(string message) => Messages.Add(message);
    }

    private readonly Garage _garage = new("North Gate", 2);
    private readonly FakeClock _clock = new();
    private readonly RecordingDisplay _display = new();

    private Gate NewGate() => new(_garage, _clock, _display);

    // ----- ManualClock -----

    [Fact]
    public void ManualClock_StartsAtZero_AndAdvances()
    {
        var clock = new ManualClock();
        Assert.Equal(0, clock.Minute);
        clock.AdvanceTo(95);
        Assert.Equal(95, clock.Minute);
        clock.AdvanceTo(95);
        Assert.Equal(95, ((IClock)clock).Minute);
    }

    [Fact]
    public void ManualClock_NeverGoesBack()
    {
        var clock = new ManualClock();
        clock.AdvanceTo(95);
        Assert.Throws<ArgumentOutOfRangeException>(() => clock.AdvanceTo(94));
        Assert.Equal(95, clock.Minute);
    }

    // ----- Gate: constructor -----

    [Fact]
    public void Gate_RejectsMissingParts()
    {
        Assert.Throws<ArgumentNullException>(() => new Gate(null!, _clock, _display));
        Assert.Throws<ArgumentNullException>(() => new Gate(_garage, null!, _display));
        Assert.Throws<ArgumentNullException>(() => new Gate(_garage, _clock, null!));
    }

    // ----- Gate: entry -----

    [Fact]
    public void Enter_TakesTheTimeFromTheClock()
    {
        Gate gate = NewGate();
        _clock.Minute = 42;
        Ticket? ticket = gate.Enter(new Car("06 ABC 123", "Ada"));
        Assert.NotNull(ticket);
        Assert.Equal(42, ticket.EntryMinute);
        Assert.Equal(1, _garage.FreeSpotCount());
    }

    [Fact]
    public void Enter_ShowsTheWelcomeMessageOfYourCard()
    {
        var car = new Car("06 ABC 123", "Ada");
        Ticket? ticket = NewGate().Enter(car);
        Assert.NotNull(ticket);
        string expected = HW3ParameterCard.Message(car.Plate, $"welcome, spot {ticket.Spot.Number}");
        Assert.Equal(expected, Assert.Single(_display.Messages));
    }

    [Fact]
    public void Enter_WhenTheGarageRefuses_ShowsNoEntry()
    {
        Gate gate = NewGate();
        gate.Enter(new Car("06 ABC 123", "Ada"));
        gate.Enter(new Car("34 XY 99", "Bora"));
        _display.Messages.Clear();

        var late = new Car("35 DE 35", "Deniz");
        Assert.Null(gate.Enter(late));
        Assert.Equal(HW3ParameterCard.Message(late.Plate, "no entry"), Assert.Single(_display.Messages));
    }

    [Fact]
    public void Enter_OneMinuteBeforeClosing_IsPossible()
    {
        Assert.Equal(HW3ParameterCard.ClosingMinute, Gate.ClosingMinute);
        _clock.Minute = HW3ParameterCard.ClosingMinute - 1;
        Assert.NotNull(NewGate().Enter(new Car("06 ABC 123", "Ada")));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(60)]
    public void Enter_FromTheClosingMinuteOn_IsRefused(int minutesLater)
    {
        _clock.Minute = HW3ParameterCard.ClosingMinute + minutesLater;
        var car = new Car("06 ABC 123", "Ada");
        Assert.Null(NewGate().Enter(car));
        Assert.Equal(2, _garage.FreeSpotCount());
        Assert.Equal(HW3ParameterCard.Message(car.Plate, "gate closed"), Assert.Single(_display.Messages));
    }

    // ----- Gate: exit -----

    [Fact]
    public void Exit_ChargesTheStayMeasuredByTheClock()
    {
        Gate gate = NewGate();
        _clock.Minute = 10;
        var motorcycle = new Motorcycle("34 XY 99", "Bora");
        Ticket? ticket = gate.Enter(motorcycle);
        Assert.NotNull(ticket);
        _clock.Minute = 510;
        decimal fee = gate.Exit(ticket);
        Assert.Equal(_garage.Pricing.FeeFor(motorcycle, 500), fee);
        Assert.Equal(fee, ticket.Fee);
        Assert.Equal(2, _garage.FreeSpotCount());
    }

    [Fact]
    public void Exit_ShowsTheGoodbyeMessage_AlsoOnATurkishComputer()
    {
        CultureInfo before = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");
            Gate gate = NewGate();
            Ticket? ticket = gate.Enter(new Motorcycle("34 XY 99", "Bora"));
            Assert.NotNull(ticket);
            _display.Messages.Clear();
            _clock.Minute = 500;
            decimal fee = gate.Exit(ticket);
            string text = $"goodbye, {HW3ParameterCard.Money(fee)} TL";
            Assert.Equal(HW3ParameterCard.Message(ticket.Vehicle.Plate, text),
                Assert.Single(_display.Messages));
        }
        finally
        {
            CultureInfo.CurrentCulture = before;
        }
    }

    [Fact]
    public void Exit_AfterClosing_IsPossible()
    {
        Gate gate = NewGate();
        Ticket? ticket = gate.Enter(new Car("06 ABC 123", "Ada"));
        Assert.NotNull(ticket);
        _clock.Minute = HW3ParameterCard.ClosingMinute + 30;
        gate.Exit(ticket);
        Assert.False(ticket.IsOpen);
    }

    [Fact]
    public void Exit_WhenTheGarageThrows_ShowsNothing()
    {
        Gate gate = NewGate();
        Ticket? ticket = gate.Enter(new Car("06 ABC 123", "Ada"));
        Assert.NotNull(ticket);
        gate.Exit(ticket);
        _display.Messages.Clear();
        Assert.Throws<InvalidOperationException>(() => gate.Exit(ticket));
        Assert.Empty(_display.Messages);
    }

    [Fact]
    public void EnterAndExit_RejectNull()
    {
        Gate gate = NewGate();
        Assert.Throws<ArgumentNullException>(() => gate.Enter(null!));
        Assert.Throws<ArgumentNullException>(() => gate.Exit(null!));
        Assert.Empty(_display.Messages);
    }

    // ----- design checks -----

    [Fact]
    public void Design_TheTwoInterfaces_HaveExactlyTheirMembers()
    {
        Assert.True(typeof(IClock).IsInterface, "IClock must be an interface.");
        Assert.True(typeof(IDisplay).IsInterface, "IDisplay must be an interface.");
        Assert.Equal(new[] { "get_Minute" }, typeof(IClock).GetMethods().Select(m => m.Name).ToArray());
        Assert.Equal(new[] { "Show" }, typeof(IDisplay).GetMethods().Select(m => m.Name).ToArray());
    }

    [Fact]
    public void Design_GateDependsOnInterfaces()
    {
        ConstructorInfo constructor = Assert.Single(typeof(Gate).GetConstructors());
        Assert.Equal(new[] { typeof(Garage), typeof(IClock), typeof(IDisplay) },
            constructor.GetParameters().Select(p => p.ParameterType).ToArray());

        FieldInfo[] fields = typeof(Gate).GetFields(
            BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.True(fields.All(f => f.FieldType != typeof(ManualClock)),
            "Gate must keep an IClock, not a ManualClock.");
        Assert.True(fields.All(f => f.IsLiteral || !f.IsPublic), "Gate has a public field.");
    }

    [Fact]
    public void Design_TheLibraryDoesNotUseTheConsole()
    {
        Assembly library = typeof(Gate).Assembly;
        Assert.True(library.GetReferencedAssemblies().All(a => a.Name != "System.Console"),
            "CampusParking uses Console. Writing to the console is a detail: it belongs in CampusParking.App.");
        Assert.True(library.GetTypes().All(t => t.IsInterface || !typeof(IDisplay).IsAssignableFrom(t)),
            "The class that implements IDisplay belongs in CampusParking.App, not in the library.");
    }
}
