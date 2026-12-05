namespace Novolis.Astro.Routing;

internal static class RoutePlannerEdgeRelax
{
    public static void Relax(
        RouteEdge edge,
        string u,
        Dictionary<string, double> dist,
        Dictionary<string, RouteEdge?> prev,
        PriorityQueue<string, double> pq)
    {
        var v = edge.To.Value;
        var alt = dist[u] + edge.Cost;
        if (!TryImprove(dist, v, alt))
            return;

        CommitImprovement(dist, v, alt, edge, prev, pq);
    }

    static bool TryImprove(Dictionary<string, double> dist, string v, double alt) =>
        alt < dist[v];

    static void CommitImprovement(
        Dictionary<string, double> dist,
        string v,
        double alt,
        RouteEdge edge,
        Dictionary<string, RouteEdge?> prev,
        PriorityQueue<string, double> pq)
    {
        dist[v] = alt;
        RecordPredecessor(v, edge, prev, pq, alt);
    }

    static void RecordPredecessor(
        string v,
        RouteEdge edge,
        Dictionary<string, RouteEdge?> prev,
        PriorityQueue<string, double> pq,
        double alt)
    {
        prev[v] = edge;
        pq.Enqueue(v, alt);
    }
}