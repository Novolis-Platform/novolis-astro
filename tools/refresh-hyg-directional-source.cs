// Builds a reproducible, filtered HYG source slice for directional catalog codegen.
// Example:
//   dotnet run -c Release --file tools/refresh-hyg-directional-source.cs -- \
//     D:\data\hygdata_v41.csv data/hyg-coreward-spinward-150pc.json 150
//   Full local volume (no directional hard filter):
//     D:\data\hygdata_v41.csv data/hyg-150pc.json --full
//   Full local volume at a larger radius:
//     D:\data\hygdata_v41.csv data/hyg-250pc.json --full 250
//     D:\data\hygdata_v41.csv data/hyg-500pc.json --full 500

#:property PublishAot=false
#:property PackAsTool=false
#:property Nullable=enable
#:property ImplicitUsings=enable
#:property TargetFramework=net11.0

using System.Globalization;
using System.Text;
using System.Text.Json;

#pragma warning disable NOV2301 // The private CSV reader keeps quote handling local to this generator.

if (args.Length is < 2 or > 4)
{
    Console.Error.WriteLine(
        "Usage: dotnet run -c Release --file tools/refresh-hyg-directional-source.cs -- "
        + "<hygdata_v41.csv> <output.json> [radiusPc|--full [radiusPc]]");
    return 2;
}

var inputPath = Path.GetFullPath(args[0]);
var outputPath = Path.GetFullPath(args[1]);
var fullVolume = args.Length >= 3
    && string.Equals(args[2], "--full", StringComparison.OrdinalIgnoreCase);
if ((!fullVolume && args.Length > 3)
    || (fullVolume && args.Length == 3 && args[2] != "--full"))
{
    Console.Error.WriteLine("Usage: ... <output.json> [radiusPc|--full [radiusPc]]");
    return 2;
}

var radiusPc = fullVolume
    ? args.Length == 4 ? ParseRadius(args[3]) : 150d
    : args.Length == 3 ? ParseRadius(args[2]) : 150d;

if (!File.Exists(inputPath))
    throw new FileNotFoundException("HYG CSV source was not found.", inputPath);

var rows = ReadRows(File.ReadAllText(inputPath));
if (rows.Count == 0)
    throw new InvalidDataException("The HYG CSV source has no data rows.");

var header = rows[0]
    .Select((name, index) => (Name: name.Trim(), Index: index))
    .ToDictionary(item => item.Name, item => item.Index, StringComparer.OrdinalIgnoreCase);

var sourceRows = rows
    .Skip(1)
    .Select(row => ParseRow(row, header))
    .Where(row => row is not null)
    .Select(row => row!)
    .ToList();

var sol = sourceRows.SingleOrDefault(row => row.Id == 0)
    ?? throw new InvalidDataException("The HYG CSV source must contain id 0 for Sol.");
var solX = sol.X!.Value;
var solY = sol.Y!.Value;
var solZ = sol.Z!.Value;
var radiusSquared = radiusPc * radiusPc;

var selected = sourceRows
    .Where(row =>
    {
        var x = (double)(row.X!.Value - solX);
        var y = (double)(row.Y!.Value - solY);
        var z = (double)(row.Z!.Value - solZ);
        var galactic = GalacticFromEquatorial(x, y, z);
        var distanceSquared =
            galactic.X * galactic.X
            + galactic.Y * galactic.Y
            + galactic.Z * galactic.Z;
        return distanceSquared <= radiusSquared + 1e-9
            && (fullVolume
                || (galactic.X >= -1e-9 && galactic.Y >= -1e-9));
    })
    .OrderBy(row => row.Id)
    .ToList();

if (selected.Count == 0 || selected.All(row => row.Id != 0))
    throw new InvalidDataException("The directional HYG slice must retain Sol.");

var options = new JsonSerializerOptions
{
    WriteIndented = true,
};
Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
File.WriteAllText(outputPath, JsonSerializer.Serialize(selected, options), new UTF8Encoding(false));

Console.WriteLine(
    $"Wrote {selected.Count} HYG rows within {radiusPc.ToString(CultureInfo.InvariantCulture)} pc "
    + (fullVolume ? "in the full local volume to " : "in the coreward/spinward (+X/+Y) sector to ")
    + outputPath);
return 0;

static double ParseRadius(string value)
{
    if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var radius)
        || !double.IsFinite(radius)
        || radius <= 0)
    {
        throw new ArgumentOutOfRangeException(nameof(value), "Radius must be a positive number of parsecs.");
    }

    return radius;
}

static HygSourceRow? ParseRow(
    IReadOnlyList<string> row,
    IReadOnlyDictionary<string, int> header)
{
    if (!TryGet(row, header, "id", out var idText)
        || !int.TryParse(idText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
    {
        return null;
    }

    return new HygSourceRow
    {
        Id = id,
        Hip = Optional(TryGet(row, header, "hip", out var hip) ? hip : null),
        Hd = Optional(TryGet(row, header, "hd", out var hd) ? hd : null),
        Gl = Optional(TryGet(row, header, "gl", out var gl) ? gl : null),
        Bf = Optional(TryGet(row, header, "bf", out var bf) ? bf : null),
        Proper = Optional(TryGet(row, header, "proper", out var proper) ? proper : null),
        Ra = Decimal(row, header, "ra"),
        Dec = Decimal(row, header, "dec"),
        Dist = Decimal(row, header, "dist"),
        Mag = Decimal(row, header, "mag"),
        Spect = Optional(TryGet(row, header, "spect", out var spect) ? spect : null),
        X = Decimal(row, header, "x"),
        Y = Decimal(row, header, "y"),
        Z = Decimal(row, header, "z"),
        Lum = Decimal(row, header, "lum"),
        Absmag = Decimal(row, header, "absmag"),
    };
}

static decimal? Decimal(
    IReadOnlyList<string> row,
    IReadOnlyDictionary<string, int> header,
    string name) =>
    TryGet(row, header, name, out var value)
        && decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed)
        ? parsed
        : null;

static string? Optional(string? value) =>
    string.IsNullOrWhiteSpace(value) ? null : value;

static bool TryGet(
    IReadOnlyList<string> row,
    IReadOnlyDictionary<string, int> header,
    string name,
    out string value)
{
    if (header.TryGetValue(name, out var index) && index < row.Count)
    {
        value = row[index].Trim();
        return true;
    }

    value = "";
    return false;
}

static List<string[]> ReadRows(string text)
{
    var rows = new List<string[]>();
    var fields = new List<string>();
    var field = new StringBuilder();
    var inQuotes = false;

    for (var index = 0; index < text.Length; index++)
    {
        var character = text[index];
        if (character == '"')
        {
            if (inQuotes && index + 1 < text.Length && text[index + 1] == '"')
            {
                field.Append('"');
                index++;
            }
            else
            {
                inQuotes = !inQuotes;
            }

            continue;
        }

        if (character == ',' && !inQuotes)
        {
            fields.Add(field.ToString());
            field.Clear();
            continue;
        }

        if ((character == '\n' || character == '\r') && !inQuotes)
        {
            if (character == '\r'
                && index + 1 < text.Length
                && text[index + 1] == '\n')
            {
                index++;
            }

            fields.Add(field.ToString());
            field.Clear();
            if (fields.Any(value => value.Length > 0))
                rows.Add(fields.ToArray());
            fields.Clear();
            continue;
        }

        field.Append(character);
    }

    if (field.Length > 0 || fields.Count > 0)
    {
        fields.Add(field.ToString());
        rows.Add(fields.ToArray());
    }

    return rows;
}

static (double X, double Y, double Z) GalacticFromEquatorial(double x, double y, double z) =>
    (
        -0.0548755604 * x - 0.8734370902 * y - 0.4838350155 * z,
         0.4941094279 * x - 0.4448296300 * y + 0.7469822445 * z,
        -0.8676661490 * x - 0.1980763734 * y + 0.4559837762 * z);

sealed class HygSourceRow
{
    public int Id { get; init; }
    public string? Hip { get; init; }
    public string? Hd { get; init; }
    public string? Gl { get; init; }
    public string? Bf { get; init; }
    public string? Proper { get; init; }
    public decimal? Ra { get; init; }
    public decimal? Dec { get; init; }
    public decimal? Dist { get; init; }
    public decimal? Mag { get; init; }
    public string? Spect { get; init; }
    public decimal? X { get; init; }
    public decimal? Y { get; init; }
    public decimal? Z { get; init; }
    public decimal? Lum { get; init; }
    public decimal? Absmag { get; init; }
}
