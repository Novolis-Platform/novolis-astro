namespace Novolis.Astro.Catalog;

internal readonly struct HygCsvColumnMap
{
    public int Id { get; init; }
    public int Name { get; init; }
    public int X { get; init; }
    public int Y { get; init; }
    public int Z { get; init; }
    public int Spect { get; init; }
    public int Lum { get; init; }
    public int AbsMag { get; init; }
    public int Teff { get; init; }

    public static HygCsvColumnMap Parse(IReadOnlyList<string> headers)
    {
        var map = new HygCsvColumnMap
        {
            Id = IndexOf(headers, "id", "starid", "hip"),
            Name = IndexOf(headers, "name", "proper", "gl"),
            X = IndexOf(headers, "x", "xly", "x_pc"),
            Y = IndexOf(headers, "y", "yly", "y_pc"),
            Z = IndexOf(headers, "z", "zly", "z_pc"),
            Spect = IndexOf(headers, "spect", "spectral", "sp_type"),
            Lum = IndexOf(headers, "lum", "luminosity", "lum_solar"),
            AbsMag = IndexOf(headers, "absmag", "abs_mag", "absolute_magnitude"),
            Teff = IndexOf(headers, "teff", "teff_k", "effective_temperature"),
        };

        if (map.Id < 0 || map.X < 0 || map.Y < 0 || map.Z < 0)
            throw new InvalidOperationException("CSV must include id and x,y,z columns.");
        return map;
    }

    private static int IndexOf(IReadOnlyList<string> headers, params string[] names)
    {
        for (var i = 0; i < headers.Count; i++)
        {
            var header = headers[i].Trim().Trim('"');
            foreach (var name in names)
            {
                if (string.Equals(header, name, StringComparison.OrdinalIgnoreCase))
                    return i;
            }
        }

        return -1;
    }
}