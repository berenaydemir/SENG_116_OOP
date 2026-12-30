using System;
using System.Collections.Generic;
using CampusParking;

Console.WriteLine("=== Campus Parking - HW3 ===");

var clock = new ManualClock();
var display = new ConsoleDisplay();

var northGate = new Garage("North Gate", 3);
var library = new Garage("Library", 2, new FlatPricing());

ShowGarage(northGate);
ShowGarage(library);

Vehicle[] vehicles =
{
    new Car("06ABC123", "Ada"),
    new Motorcycle("34 XY 99", "Bora"),
    new ElectricCar("06 EV 2024", "Cem", 60),
    new Vehicle("35 DE 35", "Deniz")
};

Console.WriteLine("Vehicles:");
foreach (Vehicle vehicle in vehicles)
{
    Console.WriteLine($"{vehicle} (fee factor {vehicle.FeeFactor:0.00})");
}

// Part B: Gate + ManualClock (giriş, kapanış öncesi/sonrası kontrol ve çıkış)
var gate = new Gate(northGate, clock, display);

clock.AdvanceTo(720);
Ticket? t1 = gate.Enter(vehicles[0]);
Ticket? t2 = ShowEntry(northGate, vehicles[1], 5);
Ticket? t3 = ShowEntry(northGate, vehicles[2], 12);
Ticket? t4 = ShowEntry(library, vehicles[3], 20);

ShowSpots(northGate);

clock.AdvanceTo(780); // kapanış saati sonrası red
_ = gate.Enter(new Car("06XYZ999", "Efe"));

clock.AdvanceTo(840); // çıkış
if (t1 is not null)
{
    _ = gate.Exit(t1);
}

if (t2 is not null) ShowExit(northGate, t2, 95);
if (t3 is not null) ShowExit(northGate, t3, 140);
if (t4 is not null) ShowExit(library, t4, 260);

ShowGarage(northGate);
ShowGarage(library);

// Part A & C: BikeLocker, Statement (foreach + SortedBy) ve ReportFile
var locker = new BikeLocker(2, "Beren", 1); // 210 TL
var statement = new Statement("Beren");
if (t1 is not null) statement.Add(t1);
statement.Add(locker);

Console.WriteLine("Statement (foreach order):");
foreach (IBillable item in statement)
{
    Console.WriteLine($"  {item.Describe()}");
}

Console.WriteLine("Statement (ByAmountDescending):");
List<IBillable> sorted = statement.SortedBy(new ByAmountDescending());
foreach (IBillable item in sorted)
{
    Console.WriteLine($"  {item.Amount:0.00} TL - {item.Describe()}");
}

var reportLines = new List<IReportLine>();
if (t1 is not null) reportLines.Add(t1);
reportLines.Add(locker);

ReportFile.Write("campus_report.txt", reportLines);
Console.WriteLine("Saved campus_report.txt");

static void ShowGarage(Garage garage)
{
    Console.WriteLine($"{garage} ({garage.Pricing.Name} pricing)");
}

static Ticket? ShowEntry(Garage garage, Vehicle vehicle, int minute)
{
    string time = $"[{minute,3}]";
    Ticket? ticket = garage.Enter(vehicle, minute);
    if (ticket == null)
    {
        Console.WriteLine($"{time} {vehicle} cannot enter {garage.Name}");
    }
    else
    {
        string where = $"{garage.Name}, ticket {ticket.Number}";
        where += $", spot {ticket.Spot.Number}";
        Console.WriteLine($"{time} {vehicle} -> {where}");
    }
    return ticket;
}

static void ShowExit(Garage garage, Ticket ticket, int minute)
{
    string time = $"[{minute,3}]";
    decimal fee = garage.Exit(ticket, minute);
    int stay = minute - ticket.EntryMinute;
    string who = ticket.Vehicle.ToString();
    Console.WriteLine($"{time} {who} leaves after {stay} min, fee {fee:0.##} TL");
}

static void ShowSpots(Garage garage)
{
    for (int number = 1; number <= garage.Capacity; number++)
    {
        Console.WriteLine("  " + garage.GetSpot(number));
    }
}

sealed class ConsoleDisplay : IDisplay
{
    public void Show(string message) => Console.WriteLine(message);
}
