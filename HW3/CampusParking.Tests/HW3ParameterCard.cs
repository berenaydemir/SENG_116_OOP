// SENG 116 - HW3 given file, v1.0. Do not modify.
// Computes your HW3 parameter card from StudentInfo.Number.

using System.Globalization;
using System.Text;

namespace CampusParking.Tests;

internal static class HW3ParameterCard
{
    public const string FileName = "MyParameters3.txt";

    // ----- the values of the card -----

    private static readonly int[] Picks = ComputePicks(StudentInfo.Number);

    private static int TicketStyle => Picks[0] % 4;
    private static int MessageStyle => Picks[1] % 4;

    public static string Separator => new[] { ";", "|", "#" }[Picks[2] % 3];
    public static decimal LockerPrice => new[] { 120m, 150m, 180m, 210m, 240m }[Picks[3] % 5];
    public static int ClosingMinute => new[] { 780, 840, 900, 960 }[Picks[4] % 4];

    // ----- expected texts -----

    public static string TicketText(int number, string plate, int spot) => TicketStyle switch
    {
        0 => $"Ticket {number}: {plate} at spot {spot}",
        1 => $"{plate} at spot {spot} (ticket {number})",
        2 => $"Ticket {number} - spot {spot} - {plate}",
        _ => $"[{number}] {plate}, spot {spot}"
    };

    public static string TicketText(Ticket ticket) =>
        TicketText(ticket.Number, ticket.Vehicle.Plate, ticket.Spot.Number);

    public static string Message(string plate, string text) => MessageStyle switch
    {
        0 => $"{plate}: {text}",
        1 => $"{text} ({plate})",
        2 => $"[{plate}] {text}",
        _ => $"{text} - {plate}"
    };

    public static string Line(string kind, int number, string who, decimal amount) =>
        string.Join(Separator, kind,
            number.ToString(CultureInfo.InvariantCulture), who, Money(amount));

    public static string Money(decimal amount) =>
        amount.ToString("0.00", CultureInfo.InvariantCulture);

    // ----- the card as a text file -----

    public static string Write()
    {
        string path = Path.Combine(HomeworkFolder(), FileName);
        File.WriteAllText(path, Text());
        return path;
    }

    private static string Text()
    {
        string plate = Vehicle.NormalizePlate("06 ABC 123");
        var text = new StringBuilder();
        text.AppendLine($"SENG 116 - HW3 parameter card for student {StudentInfo.Number}");
        text.AppendLine("(The values of MyParameters.txt and MyParameters2.txt stay as they are.)");
        text.AppendLine();
        text.AppendLine("Part A - Ticket.Describe()");
        text.AppendLine($"  Format              : {TicketText(7, plate, 2)}");
        text.AppendLine("  (ticket 7, spot 2)");
        text.AppendLine();
        text.AppendLine("Part A - Lines for the accounting office (IReportLine)");
        text.AppendLine($"  Separator           : {Separator}");
        text.AppendLine($"  Ticket 7, fee 24 TL : {Line("TICKET", 7, plate, 24m)}");
        text.AppendLine($"  Locker 4, 3 months  : {Line("LOCKER", 4, "Ada", 3 * LockerPrice)}");
        text.AppendLine();
        text.AppendLine("Part A - Bicycle lockers");
        text.AppendLine($"  Price per month     : {LockerPrice.ToString("0", CultureInfo.InvariantCulture)} TL");
        text.AppendLine();
        text.AppendLine("Part B - Gate");
        text.AppendLine($"  Closing minute      : {ClosingMinute}");
        text.AppendLine($"  Entry               : {Message(plate, "welcome, spot 2")}");
        text.AppendLine($"  Garage refuses      : {Message(plate, "no entry")}");
        text.AppendLine($"  After closing       : {Message(plate, "gate closed")}");
        text.AppendLine($"  Exit                : {Message(plate, "goodbye, 24.00 TL")}");
        return text.ToString();
    }

    // The folder that contains the solution file and CampusParking.Tests.
    private static string HomeworkFolder()
    {
        DirectoryInfo? folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder != null)
        {
            bool hasSolution = folder.GetFiles("*.slnx").Length > 0
                || folder.GetFiles("*.sln").Length > 0;
            if (hasSolution && Directory.Exists(Path.Combine(folder.FullName, "CampusParking.Tests")))
            {
                return folder.FullName;
            }
            folder = folder.Parent;
        }
        throw new InvalidOperationException(
            "The folder with the solution file was not found. Run dotnet test in the HW3 folder.");
    }

    // A small, fixed hash of the student number: the same on every computer.
    private static int[] ComputePicks(string studentNumber)
    {
        uint hash = 2166136261;
        foreach (char c in "HW3:" + studentNumber.Trim())
        {
            hash = unchecked((hash ^ c) * 16777619);
        }
        var picks = new int[5];
        for (int i = 0; i < picks.Length; i++)
        {
            hash = unchecked(hash * 1664525 + 1013904223);
            picks[i] = (int)((hash >> 12) & 0xFFFF);
        }
        return picks;
    }
}
