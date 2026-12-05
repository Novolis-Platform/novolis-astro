using Novolis.Astro.Abstractions;

namespace Novolis.Astro.Routing;

internal static class RoutePlannerDijkstra
{
    public static RouteResult Find(
        string from,
        string to,
        RouteGraph graph,
        ITransitProfile? transitProfile)
    {
        if (!graph.Adjacency.ContainsKey(from) || !graph.Adjacency.ContainsKey(to))
            return new RouteResult([], false, new RouteAccumulation());

        var dist = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        var prev = new Dictionary<string, RouteEdge?>(StringComparer.OrdinalIgnoreCase);
        var pq = new PriorityQueue<string, double>();

        RoutePlannerSearchInit.Initialize(graph, from, dist, prev, pq);

        while (pq.TryDequeue(out var u, out var priority))
        {
            if (priority > dist[u])
                continue;
            if (string.Equals(u, to, StringComparison.OrdinalIgnoreCase))
                break;

            if (!graph.Adjacency.TryGetValue(u, out var edges))
                continue;

            foreach (var edge in edges)
                RoutePlannerEdgeRelax.Relax(edge, u, dist, prev, pq);
        }

        if (double.IsPositiveInfinity(dist[to]))
            return new RouteResult([], false, new RouteAccumulation());

        return Reconstruct(from, to, prev, transitProfile);
    }

    static RouteResult Reconstruct(
        string from,
        string to,
        Dictionary<string, RouteEdge?> prev,
        ITransitProfile? transitProfile)
    {
        var edgesBack = new List<RouteEdge>();
        for (var cur = to; prev[cur] is { } edge; cur = edge.From.Value)
            edgesBack.Add(edge);
        edgesBack.Reverse();

        var waypoints = new List<string> { from };
        var accumulation = new RouteAccumulation();
        foreach (var edge in edgesBack)
        {
            waypoints.Add(edge.To.Value);
            var duration = 0.0;
            if (transitProfile is not null)
            {
                var te = transitProfile.Evaluate(edge.From, edge.To, edge.DistanceLy, edge.BandTag);
                duration = te.DurationSeconds;
            }

            accumulation.AddHop(edge.DistanceLy, edge.Cost, duration, edge.BandTag);
        }

        return new RouteResult(waypoints, true, accumulation);
    }
}