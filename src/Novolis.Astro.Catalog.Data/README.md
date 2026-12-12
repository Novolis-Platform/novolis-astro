<!-- novolis-pkg-brand:start -->
[![Novolis](https://raw.githubusercontent.com/Novolis-Platform/.github/main/brand/logo-icon.png)](https://novolis-platform.github.io/.github/novolis-astro/)

[Novolis](https://github.com/Novolis-Platform) · [Docs](https://novolis-platform.github.io/.github/novolis-astro/) · [Source](https://github.com/Novolis-Platform/novolis-astro)
<!-- novolis-pkg-brand:end -->

# Novolis.Astro.Catalog.Data

Pregenerated stellar catalog packs as stable `IReadOnlyList<StarSystem>` sequences.

## Install

```bash
dotnet add package Novolis.Astro.Catalog.Data
```

## Quick start

```csharp
using Novolis.Astro.Catalog;
using Novolis.Astro.Catalog.Data;

var catalog = CatalogPacks.ToCatalog(CatalogPacks.NearSol100);
```

## Packs

| Property | Contents |
|----------|----------|
| `CatalogPacks.NearSol100` | 100 nearest systems (Johnston galactic XYZ, ly) |
| `CatalogPacks.HygLocal1901` | Local HYG-style slice (~1901); XYZ converted pc→ly |
| `CatalogPacks.HygLocal1901Galactic` | The same 1901 HYG rows, Sol-centered and rotated to galactic XYZ in ly |
| `CatalogPacks.HygFull150pc` | 41,629 HYG v4.1 rows within 150 pc, in the full Sol-centered galactic volume |
| `CatalogPacks.HygFull250pc` | 68,324 HYG v4.1 rows within 250 pc, in the full Sol-centered galactic volume |
| `CatalogPacks.HygFull500pc` | 97,779 HYG v4.1 rows within 500 pc, in the full Sol-centered galactic volume |
| `CatalogPacks.HygCorewardSpinward150pc` | 9,887 HYG v4.1 rows within 150 pc, in the coreward/spinward (`+X/+Y`) sector |

## API

| Type | Role |
|------|------|
| `CatalogPacks` | Generated `NearSol100`, `HygLocal1901`, `HygLocal1901Galactic`, `HygFull150pc`, `HygFull250pc`, `HygFull500pc`, and `HygCorewardSpinward150pc` lists; `ToCatalog(pack)` → `StarCatalog` |
| `CatalogPackProvenance` | Source file, coordinate frame, Sol normalization, record count, and committed source SHA-256 for each generated pack |

## Refresh

After updating files under `novolis-astro/data/`:

```bash
dotnet run -c Release --file tools/pregen-catalog.cs
```

Commit the regenerated `src/Novolis.Astro.Catalog.Data/Generated/*.g.cs` files.

## Related

| Package | When to use |
|---------|-------------|
| `Novolis.Astro.Catalog` | Runtime catalog queries and CSV import |
| `Novolis.Astro.Routing` | Route planning over pack systems |

