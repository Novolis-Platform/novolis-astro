using Novolis.Astro.Abstractions;
using Novolis.Astro.Catalog;

namespace Novolis.Astro.Catalog.Data;

/// <summary>Runtime access to named generated catalog packs.</summary>
public static class CatalogPackAccess
{
    /// <summary>Builds an indexed catalog from a named pack sequence.</summary>
    public static StarCatalog ToCatalog(IReadOnlyList<StarSystem> pack) => StarCatalog.From(pack);

    /// <summary>Builds an indexed catalog from enriched, Sol-normalized pack entries.</summary>
    public static StarCatalog ToCatalog(IReadOnlyList<CelestialCatalogEntry> pack) =>
        StarCatalog.From(pack.Select(ToStarSystem));

    /// <summary>Gets enriched entries from the named generated pack.</summary>
    public static IReadOnlyList<CelestialCatalogEntry> GetEntries(CatalogPackId pack) =>
        pack switch
        {
            CatalogPackId.NearSol100 => CatalogPacks.NearSol100Entries,
            CatalogPackId.HygLocal1901 => CatalogPacks.HygLocal1901Entries,
            CatalogPackId.HygLocal1901Galactic => CatalogPacks.HygLocal1901GalacticEntries,
            CatalogPackId.HygFull150pc => CatalogPacks.HygFull150pcEntries,
            CatalogPackId.HygFull250pc => CatalogPacks.HygFull250pcEntries,
            CatalogPackId.HygFull500pc => CatalogPacks.HygFull500pcEntries,
            CatalogPackId.HygCorewardSpinward150pc => CatalogPacks.HygCorewardSpinward150pcEntries,
            _ => throw new ArgumentOutOfRangeException(nameof(pack), pack, "Unknown catalog pack."),
        };

    /// <summary>Gets source and normalization provenance from the named generated pack.</summary>
    public static CatalogPackProvenance GetProvenance(CatalogPackId pack) =>
        pack switch
        {
            CatalogPackId.NearSol100 => CatalogPacks.NearSol100Provenance,
            CatalogPackId.HygLocal1901 => CatalogPacks.HygLocal1901Provenance,
            CatalogPackId.HygLocal1901Galactic => CatalogPacks.HygLocal1901GalacticProvenance,
            CatalogPackId.HygFull150pc => CatalogPacks.HygFull150pcProvenance,
            CatalogPackId.HygFull250pc => CatalogPacks.HygFull250pcProvenance,
            CatalogPackId.HygFull500pc => CatalogPacks.HygFull500pcProvenance,
            CatalogPackId.HygCorewardSpinward150pc => CatalogPacks.HygCorewardSpinward150pcProvenance,
            _ => throw new ArgumentOutOfRangeException(nameof(pack), pack, "Unknown catalog pack."),
        };

    /// <summary>Opens the packageable NDJSON snapshot for the named generated pack.</summary>
    public static Stream OpenNdjson(CatalogPackId pack)
    {
        var resourceName = ResolveNdjsonResource(pack);
        return typeof(CatalogPacks).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException(
                $"The generated catalog snapshot '{resourceName}' was not embedded.");
    }

    private static string ResolveNdjsonResource(CatalogPackId pack) =>
        pack switch
        {
            CatalogPackId.NearSol100 => "Novolis.Astro.Catalog.Data.Generated.NearSol100.ndjson",
            CatalogPackId.HygLocal1901 => "Novolis.Astro.Catalog.Data.Generated.HygLocal1901.ndjson",
            CatalogPackId.HygLocal1901Galactic => "Novolis.Astro.Catalog.Data.Generated.HygLocal1901Galactic.ndjson",
            CatalogPackId.HygFull150pc => "Novolis.Astro.Catalog.Data.Generated.HygFull150pc.ndjson",
            CatalogPackId.HygFull250pc => "Novolis.Astro.Catalog.Data.Generated.HygFull250pc.ndjson",
            CatalogPackId.HygFull500pc => "Novolis.Astro.Catalog.Data.Generated.HygFull500pc.ndjson",
            CatalogPackId.HygCorewardSpinward150pc => "Novolis.Astro.Catalog.Data.Generated.HygCorewardSpinward150pc.ndjson",
            _ => throw new ArgumentOutOfRangeException(nameof(pack), pack, "Unknown catalog pack."),
        };

    private static StarSystem ToStarSystem(CelestialCatalogEntry entry) =>
        new(
            entry.Id,
            entry.Name,
            entry.SolRelativeCartesian,
            entry.SpectralClass,
            entry.Tags,
            entry.LuminositySolar,
            effectiveTemperatureK: null,
            entry.SpectralDesignation,
            entry.AbsoluteMagnitude);
}
