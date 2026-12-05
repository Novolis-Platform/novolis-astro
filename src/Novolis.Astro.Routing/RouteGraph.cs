using Novolis.Astro.Abstractions;
using Novolis.Astro.Catalog;

namespace Novolis.Astro.Routing;

/// <summary>Adjacency graph of feasible hops.</summary>
public sealed class RouteGraph
{
    /// <summary>Creates a graph from precomputed adjacency.</summary>
    public RouteGraph(IReadOnlyDictionary<string, IReadOnlyList<RouteEdge>> adjacency) =>
        Adjacency = adjacency;

    /// <summary>Outgoing edges keyed by system id string.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<RouteEdge>> Adjacency { get; }

    /// <summary>Builds a dense graph of hops up to <paramref name="maxRangeLy"/> under <paramref name="costModel"/>.</summary>
    public static RouteGraph Build(
        IEnumerable<StarSystem> systems,
        double maxRangeLy,
        IHopCostModel costModel)
    {
        ArgumentNullException.ThrowIfNull(systems);
        ArgumentNullException.ThrowIfNull(costModel);

        return RouteGraphBuilder.Build(systems.ToList(), maxRangeLy, costModel);
    }
}
