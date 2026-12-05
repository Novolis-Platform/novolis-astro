using Novolis.Astro.Abstractions;

namespace Novolis.Astro.Catalog;

internal static class HygCsvSpectralParser
{
    public static SpectralClass Parse(string? spect)
    {
        if (string.IsNullOrWhiteSpace(spect))
            return SpectralClass.Unknown;

        var text = spect.Trim().ToUpperInvariant();
        if (text.Contains("WD", StringComparison.Ordinal) || text.StartsWith('D'))
            return SpectralClass.WD;

        return text[0] switch
        {
            'O' => SpectralClass.O,
            'B' => SpectralClass.B,
            'A' => SpectralClass.A,
            'F' => SpectralClass.F,
            'G' => SpectralClass.G,
            'K' => SpectralClass.K,
            'M' => SpectralClass.M,
            'L' => SpectralClass.L,
            'T' => SpectralClass.T,
            'Y' => SpectralClass.Y,
            _ => SpectralClass.Unknown,
        };
    }
}