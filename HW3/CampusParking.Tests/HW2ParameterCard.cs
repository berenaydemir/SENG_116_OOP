using System.Globalization;
using System.Text;

namespace CampusParking.Tests;

/// <summary>
/// HW2 parameter card. Computed from StudentInfo.Number; do not modify this file.
/// The values of HW1 (formats, tariff, spots, tickets) stay on your HW1 card.
/// </summary>
public static class HW2ParameterCard
{
    private static readonly string[] KindFormats = { "{0} [{1}]", "{0} <{1}>", "{0} / {1}" };
    private static readonly string[] KindFormatTexts = { "DESCRIPTION [TAG]", "DESCRIPTION <TAG>", "DESCRIPTION / TAG" };
    private static readonly decimal[] MotorcycleFactors = { 0.50m, 0.60m, 0.75m };
    private static readonly decimal[] ElectricCarFactors = { 0.70m, 0.80m, 0.90m };
    private static readonly decimal[] FlatFees = { 30m, 40m, 50m };

    public const string FileName = "MyParameters2.txt";

    public static string Number => StudentInfo.Number;

    public static bool IsValidNumber(out string problem)
    {
        string n = Number ?? "";
        if (n.Length == 0 || n == "your student number")
        {
            problem = "StudentInfo.Number is not set. Write your student number in CampusParking/StudentInfo.cs.";
            return false;
        }
        if (!n.All(char.IsAsciiDigit) || n.Length < 6 || n.Length > 12)
        {
            problem = $"StudentInfo.Number must be your student number (6 to 12 digits), but it is \"{n}\".";
            return false;
        }
        problem = "";
        return true;
    }

    private static int[] Digits()
    {
        if (!IsValidNumber(out string problem))
        {
            throw new InvalidOperationException(problem);
        }
        return Number.Select(c => c - '0').ToArray();
    }

    private static int H1 => Digits().Select((d, i) => (i + 1) * d).Sum();
    private static int S => Digits().Sum();
    private static int Q => Digits().Select(d => d * d).Sum();

    public static string KindFormat => KindFormats[H1 % 3];
    public static string KindFormatText => KindFormatTexts[H1 % 3];
    public static decimal MotorcycleFactor => MotorcycleFactors[Q % 3];
    public static decimal ElectricCarFactor => ElectricCarFactors[(H1 + S) % 3];
    public static decimal FlatFee => FlatFees[(H1 / 3 + S) % 3];

    /// <summary>A description followed by a kind tag, in the format of your card.</summary>
    public static string WithKind(string description, string tag) =>
        string.Format(CultureInfo.InvariantCulture, KindFormat, description, tag);

    /// <summary>Writes MyParameters2.txt next to the .slnx file and returns its path.</summary>
    public static string Write()
    {
        string plain = new Vehicle("06 ABC 123", "Ada").Describe();
        var inv = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.AppendLine($"SENG 116 - HW2 parameter card for student {Number}");
        sb.AppendLine("(The formats, the tariff, the spots and the ticket numbers of HW1");
        sb.AppendLine(" stay as on MyParameters.txt.)");
        sb.AppendLine();
        sb.AppendLine("Part B - Describe of a vehicle of a particular kind");
        sb.AppendLine($"  Format              : {KindFormatText}");
        sb.AppendLine($"  Plain vehicle       : {plain}   (your HW1 format, unchanged)");
        sb.AppendLine($"  Car                 : {WithKind(plain, "car")}");
        sb.AppendLine($"  Motorcycle          : {WithKind(plain, "motorcycle")}");
        sb.AppendLine($"  Electric car (60kWh): {WithKind(plain, "electric car, 60 kWh")}");
        sb.AppendLine();
        sb.AppendLine("Part B - Fee factors");
        sb.AppendLine($"  Motorcycle          : {MotorcycleFactor.ToString("0.00", inv)}");
        sb.AppendLine($"  Electric car        : {ElectricCarFactor.ToString("0.00", inv)}");
        sb.AppendLine();
        sb.AppendLine("Part C - Flat pricing");
        sb.AppendLine($"  Flat fee            : {FlatFee.ToString("0", inv)} TL");
        string path = Path.Combine(FindSolutionFolder(), FileName);
        File.WriteAllText(path, sb.ToString());
        return path;
    }

    private static string FindSolutionFolder()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            if (dir.GetFiles("*.slnx").Length > 0 || dir.GetFiles("*.sln").Length > 0)
            {
                return dir.FullName;
            }
            dir = dir.Parent;
        }
        return Directory.GetCurrentDirectory();
    }
}
