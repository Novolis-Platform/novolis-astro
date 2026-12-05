using System.Globalization;
using Novolis.Astro.Abstractions;

namespace Novolis.Astro.Catalog;

internal static class HygCsvRowParser
{
    public static bool TryParseSystem(
        IReadOnlyList<string> cols,
        HygCsvColumnMap map,
        out StarSystem system)
    {
        system = default!;
        if (cols.Count <= MaxRequiredIndex(map))
            return false;

        var id = cols[map.Id].Trim();
        if (string.IsNullOrEmpty(id))
            return false;
        if (!TryParse(cols[map.X], out var x) || !TryParse(cols[map.Y], out var y) || !TryParse(cols[map.Z], out var z))
            return false;

        var name = ReadOptional(cols, map.Name) ?? id;
        var spect = ReadOptional(cols, map.Spect);
        var lum = ReadPositiveOptional(cols, map.Lum);
        var absMag = ReadOptionalDouble(cols, map.AbsMag);
        var teff = ReadPositiveOptional(cols, map.Teff);

        system = new StarSystem(
            id,
            name,
            new StarCoords(x, y, z),
            HygCsvSpectralParser.Parse(spect),
            luminositySolar: lum,
            effectiveTemperatureK: teff,
            spectralDesignation: spect,
            absoluteMagnitude: absMag);
        return true;
    }

    private static int MaxRequiredIndex(HygCsvColumnMap map) =>
        Math.Max(Math.Max(map.Id, map.X), Math.Max(map.Y, map.Z));

    private static string? ReadOptional(IReadOnlyList<string> cols, int index) =>
        index >= 0 && index < cols.Count && !string.IsNullOrWhiteSpace(cols[index])
            ? cols[index].Trim()
            : null;

    private static double? ReadOptionalDouble(IReadOnlyList<string> cols, int index) =>
        index >= 0 && index < cols.Count && TryParse(cols[index], out var value) ? value : null;

    private static double? ReadPositiveOptional(IReadOnlyList<string> cols, int index) =>
        ReadOptionalDouble(cols, index) is { } value && value > 0 ? value : null;

    private static bool TryParse(string value, out double result) =>
        double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
}