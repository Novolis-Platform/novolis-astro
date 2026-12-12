# Design

## Stack position

`Novolis.Astro.*` is a **domain family** for stellar catalogs and interstellar logistics abstractions. It is not part of Math → Physics → Simulation.

| Owns | Does not own |
|------|----------------|
| Catalog positions (ly/pc), hop graphs, route accumulation | Force/`dt` dynamics (Physics) |
| Pregenerated catalog packs (`Catalog.Data`) | Campaign fiction overlays / route maps |
| Pluggable hop cost and transit/speed profiles | Avalonia UI |
| Assessment scorers (Kopparapu HZ + habitability) | Product content packs |
| Deterministic `SystemProfile` generation (elements + economic potentials) | In-system travel / locations; Economy facility binding |

## Catalog data

`Novolis.Astro.Catalog` is the store/query/import layer. `Novolis.Astro.Catalog.Data` ships frozen packs (`NearSol100`, `HygLocal1901`, the code-generated `HygLocal1901Galactic` view, `HygFull150pc`, `HygFull250pc`, `HygFull500pc`, and `HygCorewardSpinward150pc`) as committed `*.g.cs` (refresh via `tools/pregen-catalog.cs`). The galactic view keeps Sol at the origin and uses +X toward the Galactic center, +Y toward galactic longitude 90°/the direction of Galactic rotation, and +Z toward the North Galactic Pole. The full packs contain HYG v4.1-derived rows within 150 pc, 250 pc, and 500 pc respectively; the directional pack contains rows within 150 pc where both X and Y are non-negative.

## Habitability

`StarSystem.EstimateHabitableZone` / `AssessHabitability` use Kopparapu et al. 2013 (erratum coeffs). Conservative = runaway greenhouse → maximum greenhouse.

## System profiles

`SystemProfileGenerator` mixes a campaign seed with system id (and optional L/Teff) into a SplitMix64 PRNG, rolls element abundances from spectral biases, and derives Mining / Volatiles / Agriculture / Industry potentials. Agriculture is hard-gated to 0 for `Excluded`/`Hostile` habitability. Hosts (e.g. NearSol) map potentials to Economy seeding; Astro does not reference Economy.

## Routing

- `IHopCostModel` — feasibility + pathfinding cost (+ band tags)
- `ITransitProfile` — duration/resources (separate from cost)
- `RouteGraph` + `RoutePlanner` + `RouteAccumulation`

Stock `RangeBandCostModel.CreatePrototypeCompatible()` provides 10 ly @ 1× and 12 ly @ 3× bands for calibration against early tooling prototypes.
