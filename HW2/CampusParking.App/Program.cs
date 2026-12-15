using System;
using CampusParking;

namespace CampusParking.App;

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("=== SENG 116 HW2 - CampusParking Stage 2 Demo (240201415) ===\n");

        // 1. Polymorphic fleet stored in a single Vehicle[] array
        Vehicle[] fleet =
        {
            new Vehicle("06 GEN 001", "Deniz"),
            new Car("06 CAR 102", "Ada"),
            new Motorcycle("34 MOT 203", "Bora"),
            new ElectricCar("06 ELK 304", "Cem", 75)
        };

        Console.WriteLine("--- 1. Fleet Descriptions & Fee Factors (Polymorphism) ---");
        foreach (Vehicle v in fleet)
        {
            Console.WriteLine($"{v}  |  FeeFactor: {v.FeeFactor:0.00}");
        }

        // 2. Two garages with different pricing policies
        Garage northGate = new Garage("North Gate", 5); // Default: StandardPricing
        Garage libraryGarage = new Garage("Library Garage", 5, new FlatPricing());

        Console.WriteLine("\n--- 2. Garages Initialized ---");
        Console.WriteLine($"{northGate}  [Policy: {northGate.Pricing.Name}]");
        Console.WriteLine($"{libraryGarage}  [Policy: {libraryGarage.Pricing.Name}]");

        // 3. Same 240-minute stay compared across both policies
        Console.WriteLine("\n--- 3. 240-Minute Stay Comparison (Standard vs Flat 30 TL) ---");
        foreach (Vehicle v in fleet)
        {
            Ticket tStd = northGate.Enter(v, 0)!;
            decimal stdFee = northGate.Exit(tStd, 240);

            Ticket tFlat = libraryGarage.Enter(v, 0)!;
            decimal flatFee = libraryGarage.Exit(tFlat, 240);

            Console.WriteLine($"{v.Describe()} -> Standard: {stdFee:0.00} TL | Flat: {flatFee:0.00} TL");
        }
    }
}
