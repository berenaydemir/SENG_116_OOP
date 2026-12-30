using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace CampusParking;

public static class ReportFile
{
    public const string Separator = "#";

    public static void Write(string path, IEnumerable<IReportLine> lines)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Path cannot be empty or whitespace.", nameof(path));
        }

        if (lines is null)
        {
            throw new ArgumentNullException(nameof(lines));
        }

        using var writer = new StreamWriter(path, append: false, encoding: new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        foreach (IReportLine line in lines)
        {
            if (line is null)
            {
                throw new ArgumentNullException(nameof(lines), "Report line cannot be null.");
            }

            string text = line.Describe();
            writer.WriteLine(text);
            writer.Flush();
        }
    }

    public static void WriteAll(string path, IEnumerable<IReportLine> lines)
        => Write(path, lines);

    public static IReadOnlyList<string> ReadAll(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Path cannot be empty or whitespace.", nameof(path));
        }

        return File.ReadAllLines(path, Encoding.UTF8);
    }
}

