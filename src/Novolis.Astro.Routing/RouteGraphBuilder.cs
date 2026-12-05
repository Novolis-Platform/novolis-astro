using Novolis.Astro.Abstractions;
using Novolis.Astro.Catalog;

namespace Novolis.Astro.Routing;

internal static class RouteGraphBuilder
{
    public static RouteGraph Build(
        IReadOnlyList<StarSystem> systems,
        double maxRangeLy,
        IHopCostModel costModel)
    {
        var adjacency = systems.ToDictionary(
            s => s.Id.Value,
            _ => new List<RouteEdge>(),
            StringComparer.OrdinalIgnoreCase);

        for (var i = 0; i < systems.Count; i++)
        {
            for (var j = i + 1; j < systems.Count; j++)
                TryAddBidirectionalEdge(systems[i], systems[j], maxRangeLy, costModel, adjacency);
        }

        return new RouteGraph(ToReadOnlyAdjacency(adjacency));
    }

    private static void TryAddBidirectionalEdge(
        StarSystem a,
        StarSystem b,
        double maxRangeLy,
        IHopCostModel costModel,
        Dictionary<string, List<RouteEdge>> adjacency)
    {
        var distance = StarCoords.Distance(a.Coords, b.Coords);
        if (distance <= 0 || distance > maxRangeLy)
            return;

        var ab = costModel.Evaluate(a.Id, b.Id, distance);
        if (!ab.Feasible)
            return;

        adjacency[a.Id.Value].Add(new RouteEdge(a.Id, b.Id, distance, ab.Cost, ab.BandTag));
        adjacency[b.Id.Value].Add(new RouteEdge(b.Id, a.Id, distance, ab.Cost, ab.BandTag));
    }

    private static Dictionary<string, IReadOnlyList<RouteEdge>> ToReadOnlyAdjacency(
        Dictionary<string, List<RouteEdge>> adjacency) =>
        adjacency.ToDictionary(
            kv => kv.Key,
            kv => (IReadOnlyList<RouteEdge>)kv.Value,
            StringComparer.OrdinalIgnoreCase);
}