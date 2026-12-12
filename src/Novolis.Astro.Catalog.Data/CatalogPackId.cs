namespace Novolis.Astro.Catalog.Data;

/// <summary>Names a generated stellar catalog pack and its NDJSON snapshot.</summary>
public enum CatalogPackId
{
    /// <summary>One hundred nearby systems from the Johnston source.</summary>
    NearSol100,

    /// <summary>One thousand nine hundred one local HYG-source rows.</summary>
    HygLocal1901,

    /// <summary>The same local HYG rows rotated into Sol-centered galactic axes.</summary>
    HygLocal1901Galactic,

    /// <summary>All HYG v4.1 rows within 150 pc, rotated into Sol-centered galactic axes.</summary>
    HygFull150pc,

    /// <summary>All HYG v4.1 rows within 250 pc, rotated into Sol-centered galactic axes.</summary>
    HygFull250pc,

    /// <summary>All HYG v4.1 rows within 500 pc, rotated into Sol-centered galactic axes.</summary>
    HygFull500pc,

    /// <summary>HYG v4.1 rows within 150 pc in the coreward/spinward galactic sector.</summary>
    HygCorewardSpinward150pc,
}
