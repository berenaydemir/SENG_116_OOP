// SENG 116 - HW3 Part C given tests, v1.0. Do not modify.

namespace CampusParking.Tests;

public class HW3PartCTests
{
    private sealed class Item : IBillable
    {
        private readonly string _text;
        public decimal Amount { get; }
        public Item(string text, decimal amount) { _text = text; Amount = amount; }
        public string Describe() => _text;
    }

    private sealed class BrokenLine : IReportLine
    {
        public string Describe() => throw new InvalidOperationException("broken line");
    }

    private static Ticket Enter(Garage garage, string plate, int minute)
    {
        Ticket? ticket = garage.Enter(new Car(plate, "Ada"), minute);
        Assert.NotNull(ticket);
        return ticket;
    }

    private static string NewPath() =>
        Path.Combine(Path.GetTempPath(), $"seng116_hw3_{Guid.NewGuid():N}.txt");

    // ----- Ticket : IComparable<Ticket> -----

    [Fact]
    public void Ticket_CompareTo_OrdersByEntryMinuteThenNumber()
    {
        var garage = new Garage("North Gate", 3);
        Ticket first = Enter(garage, "06 AA 1", 20);
        Ticket second = Enter(garage, "06 AA 2", 20);
        Ticket early = Enter(garage, "06 AA 3", 5);

        Assert.True(early.CompareTo(first) < 0);
        Assert.True(first.CompareTo(early) > 0);
        Assert.True(first.CompareTo(second) < 0);
        Assert.True(second.CompareTo(first) > 0);
        Assert.Equal(0, first.CompareTo(first));
    }

    [Fact]
    public void Ticket_CompareTo_PutsNullFirst()
    {
        Ticket ticket = Enter(new Garage("North Gate", 1), "06 AA 1", 0);
        Assert.True(ticket.CompareTo(null) > 0);
    }

    [Fact]
    public void ListOfTickets_CanBeSorted()
    {
        var north = new Garage("North Gate", 3);
        var library = new Garage("Library", 3);
        Ticket c = Enter(north, "06 AA 1", 60);
        Ticket a = Enter(library, "06 AA 2", 7);
        Ticket b = Enter(north, "06 AA 3", 30);

        var tickets = new List<Ticket> { c, a, b };
        tickets.Sort();
        Assert.Same(a, tickets[0]);
        Assert.Same(b, tickets[1]);
        Assert.Same(c, tickets[2]);
    }

    // ----- ByAmountDescending : IComparer<IBillable> -----

    [Fact]
    public void ByAmountDescending_PutsTheLargestAmountFirst()
    {
        IComparer<IBillable> order = new ByAmountDescending();
        Assert.True(order.Compare(new Item("a", 100m), new Item("b", 20m)) < 0);
        Assert.True(order.Compare(new Item("a", 20.10m), new Item("b", 20.90m)) > 0);
    }

    [Fact]
    public void ByAmountDescending_OrdersEqualAmountsByDescription()
    {
        IComparer<IBillable> order = new ByAmountDescending();
        Assert.True(order.Compare(new Item("a", 20m), new Item("b", 20m)) < 0);
        Assert.True(order.Compare(new Item("b", 20m), new Item("a", 20m)) > 0);
        Assert.Equal(0, order.Compare(new Item("a", 20m), new Item("a", 20m)));
    }

    [Fact]
    public void ByAmountDescending_PutsNullFirst()
    {
        IComparer<IBillable> order = new ByAmountDescending();
        var item = new Item("a", 20m);
        Assert.True(order.Compare(null, item) < 0);
        Assert.True(order.Compare(item, null) > 0);
        Assert.Equal(0, order.Compare(null, null));
    }

    // ----- Statement : IEnumerable<IBillable> -----

    [Fact]
    public void Statement_CanBeUsedInForeach_InTheOrderOfAdding()
    {
        var statement = new Statement("Ada");
        statement.Add(new Item("b", 1m));
        statement.Add(new Item("a", 3m));
        statement.Add(new Item("c", 2m));

        var seen = new List<string>();
        foreach (IBillable item in statement)
        {
            seen.Add(item.Describe());
        }
        Assert.Equal(new[] { "b", "a", "c" }, seen.ToArray());
    }

    [Fact]
    public void Statement_SortedBy_ReturnsANewListAndKeepsItsOwnOrder()
    {
        var statement = new Statement("Ada");
        statement.Add(new Item("b", 1m));
        statement.Add(new BikeLocker(4, "Ada", 1));
        statement.Add(new Item("c", 2m));

        List<IBillable> sorted = statement.SortedBy(new ByAmountDescending());
        Assert.Equal(new[] { "Locker 4: Ada, 1 month(s)", "c", "b" },
            sorted.Select(i => i.Describe()).ToArray());

        sorted.Clear();
        Assert.Equal(3, statement.Count);
        Assert.Equal(new[] { "b", "Locker 4: Ada, 1 month(s)", "c" },
            statement.Select(i => i.Describe()).ToArray());
    }

    [Fact]
    public void Statement_SortedBy_RejectsNull()
    {
        Assert.Throws<ArgumentNullException>(() => new Statement("Ada").SortedBy(null!));
    }

    // ----- ReportFile -----

    [Fact]
    public void ReportFile_WritesOneLinePerItem()
    {
        string path = NewPath();
        try
        {
            Ticket ticket = Enter(new Garage("North Gate", 1), "06 AA 1", 0);
            var locker = new BikeLocker(4, "Ada", 2);
            ReportFile.Write(path, new List<IReportLine> { ticket, locker });
            Assert.Equal(new[]
            {
                HW3ParameterCard.Line("TICKET", ticket.Number, ticket.Vehicle.Plate, 0m),
                HW3ParameterCard.Line("LOCKER", 4, "Ada", 2 * HW3ParameterCard.LockerPrice)
            }, File.ReadAllLines(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void ReportFile_AcceptsAListOfTickets_AndReplacesAnOldFile()
    {
        string path = NewPath();
        try
        {
            File.WriteAllText(path, "old text\nold text\nold text\n");
            var tickets = new List<Ticket> { Enter(new Garage("North Gate", 1), "06 AA 1", 0) };
            ReportFile.Write(path, tickets);
            Assert.Single(File.ReadAllLines(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void ReportFile_RejectsInvalidArguments()
    {
        Assert.Throws<ArgumentException>(() => ReportFile.Write(" ", new List<IReportLine>()));
        Assert.Throws<ArgumentNullException>(() => ReportFile.Write(NewPath(), null!));
    }

    [Fact]
    public void ReportFile_ReleasesTheFile_EvenAfterAnException()
    {
        string path = NewPath();
        try
        {
            var lines = new List<IReportLine> { new BikeLocker(4, "Ada", 2), new BrokenLine() };
            Assert.Throws<InvalidOperationException>(() => ReportFile.Write(path, lines));

            // The first line must be in the file, and nobody may still hold the file open.
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None);
            using var reader = new StreamReader(stream);
            Assert.Equal(
                HW3ParameterCard.Line("LOCKER", 4, "Ada", 2 * HW3ParameterCard.LockerPrice),
                reader.ReadLine());
        }
        finally
        {
            try { File.Delete(path); } catch (IOException) { }
        }
    }
}
