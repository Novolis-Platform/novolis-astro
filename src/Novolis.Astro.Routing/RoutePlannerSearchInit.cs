namespace Novolis.Astro.Routing;

internal static class RoutePlannerSearchInit
{
    public static void Initialize(
        RouteGraph graph,
        string from,
        Dictionary<string, double> dist,
        Dictionary<string, RouteEdge?> prev,
        PriorityQueue<string, double> pq)
    {
        ResetNodes(graph, dist, prev);
        dist[from] = 0;
        pq.Enqueue(from, 0);
    }

    static void ResetNodes(
        RouteGraph graph,
        Dictionary<string, double> dist,
        Dictionary<string, RouteEdge?> prev)
    {
        foreach (var id in graph.Adjacency.Keys)
            ResetNode(id, dist, prev);
    }

    static void ResetNode(
        string id,
        Dictionary<string, double> dist,
        Dictionary<string, RouteEdge?> prev)
    {
        dist[id] = double.PositiveInfinity;
        ClearPredecessor(id, prev);
    }

    static void ClearPredecessor(string id, Dictionary<string, RouteEdge?> prev) =>
        prev[id] = null;
}