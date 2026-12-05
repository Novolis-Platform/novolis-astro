using System.Globalization;
using Novolis.Astro.Abstractions;

namespace Novolis.Astro.Catalog;

/// <summary>Minimal HYG-like CSV importer (id, name, x, y, z columns).</summary>
public static class HygCsvImporter
{
    /// <summary>Imports systems from CSV text into <paramref name="catalog"/>.</summary>
    /// <returns>Number of rows imported.</returns>
    public static int Import(string csvText, StarCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(csvText);
        ArgumentNullException.ThrowIfNull(catalog);

        var count = 0;
        using var reader = new StringReader(csvText);
        foreach (var system in Enumerate(reader))
        {
            catalog.Add(system);
            count++;
        }

        return count;
    }

    /// <summary>Streams systems from a HYG-like CSV reader (header required).</summary>
    public static IEnumerable<StarSystem> Enumerate(TextReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);

        var headerLine = reader.ReadLine();
        if (headerLine is null)
            yield break;

        var map = HygCsvColumnMap.Parse(SplitCsv(headerLine));

        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;
            var cols = SplitCsv(line);
            if (HygCsvRowParser.TryParseSystem(cols, map, out var system))
                yield return system;
        }
    }

    static bool TryParse(string s, out double value) =>
        double.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value);

    static int IndexOf(IReadOnlyList<string> headers, params string[] names)
    {
        for (var i = 0; i < headers.Count; i++)
        {
            var h = headers[i].Trim().Trim('"');
            foreach (var n in names)
            {
                if (string.Equals(h, n, StringComparison.OrdinalIgnoreCase))
                    return i;
            }
        }

        return -1;
    }

    static List<string> SplitCsv(string line)
    {
        var result = new List<string>();
        var current = new System.Text.StringBuilder();
        var inQuotes = false;
        foreach (var ch in line)
        {
            if (ch == '"')
            {
                inQuotes = !inQuotes;
                continue;
            }

            if (ch == ',' && !inQuotes)
            {
                result.Add(current.ToString());
                current.Clear();
                continue;
            }

            current.Append(ch);
        }

        result.Add(current.ToString());
        return result;
    }
}
