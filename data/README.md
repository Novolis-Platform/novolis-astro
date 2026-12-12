# Catalog data sources

The directional source `hyg-coreward-spinward-150pc.json` is a generated,
filtered slice of HYG v4.1. The upstream HYG database is licensed under
[CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/).

The full-volume sources `hyg-150pc.json`, `hyg-250pc.json`, and `hyg-500pc.json` are generated
from the same HYG CSV without the directional quadrant filter.

Refresh the filtered source from the upstream CSV with:

```powershell
dotnet run -c Release --file tools/refresh-hyg-directional-source.cs -- `
  <path-to-hygdata_v41.csv> data/hyg-coreward-spinward-150pc.json 150

dotnet run -c Release --file tools/refresh-hyg-directional-source.cs -- `
  <path-to-hygdata_v41.csv> data/hyg-150pc.json --full 150

dotnet run -c Release --file tools/refresh-hyg-directional-source.cs -- `
  <path-to-hygdata_v41.csv> data/hyg-250pc.json --full 250

dotnet run -c Release --file tools/refresh-hyg-directional-source.cs -- `
  <path-to-hygdata_v41.csv> data/hyg-500pc.json --full 500
```

The filter is applied in the Sol-centered galactic frame after the HYG
equatorial Cartesian coordinates are normalized around Sol:

- radius: 150 pc
- coreward: `+X >= 0`
- spinward: `+Y >= 0`
- vertical range: unrestricted `Z`

The catalog generator then converts parsecs to light-years and emits the
runtime C# and NDJSON artifacts. Each generated pack also records the SHA-256
of its committed source snapshot in `CatalogPackProvenance.SourceSha256`, so a
published artifact can be traced back to the exact input used by codegen.
