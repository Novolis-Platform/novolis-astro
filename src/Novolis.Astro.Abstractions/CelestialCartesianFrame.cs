namespace Novolis.Astro.Abstractions;

/// <summary>Reference frame used by Sol-relative Cartesian stellar coordinates.</summary>
public enum CelestialCartesianFrame
{
    /// <summary>
    /// Right-handed galactic axes: +X points toward the Galactic center
    /// (l=0°, b=0°), +Y toward l=90°, b=0°, and +Z toward the North Galactic
    /// Pole. The catalog origin is still Sol.
    /// </summary>
    Galactic,

    /// <summary>
    /// Right-handed equatorial J2000 axes: +X is RA=0°, Dec=0°, +Y is
    /// RA=90°, Dec=0°, and +Z is Dec=90°. The catalog origin is still Sol.
    /// </summary>
    EquatorialJ2000,
}
