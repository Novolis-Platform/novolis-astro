using Novolis.Astro.Abstractions;

namespace Novolis.Astro.Routing;

/// <summary>Dijkstra route planner over a <see cref="RouteGraph"/>.</summary>
public static class RoutePlanner
{
    /// <summary>Finds a minimum-cost route from <paramref name="fromId"/> to <paramref name="toId"/>.</summary>
    public static RouteResult Find(
        SystemId fromId,
        SystemId toId,
        RouteGraph graph,
        ITransitProfile? transitProfile = null)
    {
        ArgumentNullException.ThrowIfNull(graph);

        var from = fromId.Value;
        var to = toId.Value;
        if (string.Equals(from, to, StringComparison.OrdinalIgnoreCase))
            return new RouteResult([from], true, new RouteAccumulation());

        return RoutePlannerDijkstra.Find(from, to, graph, transitProfile);
    }
}
