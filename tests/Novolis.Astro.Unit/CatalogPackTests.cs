using Novolis.Astro.Abstractions;
using Novolis.Astro.Assessment;
using Novolis.Astro.Catalog;
using Novolis.Astro.Catalog.Data;
using Novolis.Astro.Routing;

namespace Novolis.Astro.Unit;

public sealed class CatalogPackTests
{
    [Test]
    public async Task NearSol100_Has_Sol_And_Count()
    {
        await Assert.That(CatalogPacks.NearSol100.Count).IsEqualTo(100);
        var catalog = CatalogPackAccess.ToCatalog(CatalogPacks.NearSol100);
        await Assert.That(catalog.TryGet("sol", out _)).IsTrue();
        await Assert.That(catalog.All[0].Id.Value).IsEqualTo("sol");
    }

    [Test]
    public async Task HygLocal1901_Count_And_Order_Stable()
    {
        await Assert.That(CatalogPacks.HygLocal1901.Count).IsEqualTo(1901);
        var catalog = StarCatalog.From(CatalogPacks.HygLocal1901);
        await Assert.That(catalog.Count).IsEqualTo(1901);
        await Assert.That(catalog.All[0].Id.Value).IsEqualTo("0");
        await Assert.That(catalog.All[0].Name).IsEqualTo("Sol");

        var again = StarCatalog.From(CatalogPacks.HygLocal1901);
        for (var i = 0; i < 10; i++)
            await Assert.That(again.All[i].Id.Value).IsEqualTo(catalog.All[i].Id.Value);
    }

    [Test]
    public async Task HygLocal1901Galactic_Contains_The_Expanded_Generated_View()
    {
        await Assert.That(CatalogPacks.HygLocal1901Galactic.Count).IsEqualTo(1901);
        await Assert.That(CatalogPacks.HygLocal1901GalacticProvenance.CartesianFrame)
            .IsEqualTo(CelestialCartesianFrame.Galactic);

        var catalog = StarCatalog.From(CatalogPacks.HygLocal1901Galactic);
        await Assert.That(catalog.Count).IsEqualTo(CatalogPacks.HygLocal1901.Count);
        await Assert.That(catalog.All[0].Id.Value).IsEqualTo("0");
        await Assert.That(catalog.All[0].Coords).IsEqualTo(new StarCoords(0, 0, 0));
    }

    [Test]
    public async Task HygCorewardSpinward150pc_Is_A_Generated_150pc_Galactic_Sector()
    {
        const double LyPerPc = 3.261563777;
        const double MaxRadiusLy = 150d * LyPerPc;
        var entries = CatalogPacks.HygCorewardSpinward150pcEntries;

        await Assert.That(entries.Count).IsEqualTo(9887);
        await Assert.That(entries[0].Id).IsEqualTo("0");
        await Assert.That(entries[0].SolRelativeCartesian).IsEqualTo(new StarCoords(0, 0, 0));
        await Assert.That(entries.All(entry => entry.CartesianFrame == CelestialCartesianFrame.Galactic))
            .IsTrue();
        await Assert.That(entries.All(entry =>
                entry.SolRelativeCartesian.X >= -1e-8
                && entry.SolRelativeCartesian.Y >= -1e-8
                && entry.SolRelativeCartesian.DistanceFromOrigin <= MaxRadiusLy + 1e-6))
            .IsTrue();

        var catalog = CatalogPackAccess.ToCatalog(entries);
        await Assert.That(catalog.Count).IsEqualTo(entries.Count);
    }

    [Test]
    public async Task HygFull500pc_Is_A_SolCentered_Galactic_500pc_Volume()
    {
        const double LyPerPc = 3.261563777;
        const double MaxRadiusLy = 500d * LyPerPc;
        var entries = CatalogPacks.HygFull500pcEntries;

        await Assert.That(entries.Count).IsEqualTo(97_779);
        await Assert.That(CatalogPacks.HygFull500pcProvenance.RecordCount)
            .IsEqualTo(entries.Count);
        await Assert.That(CatalogPacks.HygFull500pcProvenance.CartesianFrame)
            .IsEqualTo(CelestialCartesianFrame.Galactic);
        await Assert.That(entries[0].Id).IsEqualTo("0");
        await Assert.That(entries[0].SolRelativeCartesian).IsEqualTo(new StarCoords(0, 0, 0));
        await Assert.That(entries.All(entry => entry.CartesianFrame == CelestialCartesianFrame.Galactic))
            .IsTrue();
        await Assert.That(entries.All(entry =>
                entry.SolRelativeCartesian.DistanceFromOrigin <= MaxRadiusLy + 1e-6))
            .IsTrue();
    }

    [Test]
    public async Task NearSol_Pack_Builds_RouteGraph()
    {
        var cost = RangeBandCostModel.CreatePrototypeCompatible();
        var graph = RouteGraph.Build(CatalogPacks.NearSol100, maxRangeLy: 12, cost);
        await Assert.That(graph.Adjacency.ContainsKey("sol")).IsTrue();
        await Assert.That(graph.Adjacency["sol"].Count).IsGreaterThan(0);
    }

    [Test]
    public async Task From_Rejects_Duplicate_Ids()
    {
        var a = new StarSystem("a", "A", new StarCoords(0, 0, 0));
        var dup = new StarSystem("a", "A2", new StarCoords(1, 0, 0));
        var act = () => StarCatalog.From([a, dup]);
        await Assert.That(act).Throws<ArgumentException>();
    }
}
