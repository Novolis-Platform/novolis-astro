using Novolis.Astro.Catalog;
using Novolis.Astro.Routing;

namespace Novolis.Astro.Assessment;

/// <summary>Deterministic role assignment from <see cref="SystemProfile"/> potentials + graph degree.</summary>
public static class RoleAssigner
{
  /// <summary>Target inhabited (non-Sol) count.</summary>
  public const int TargetInhabited = 16;

  /// <summary>Target industrial count.</summary>
  public const int TargetIndustrial = 5;

  /// <summary>Target mining count.</summary>
  public const int TargetMining = 10;

  /// <summary>Target transit junction count.</summary>
  public const int TargetTransit = 20;

  /// <summary>Minimum agriculture potential for inhabited selection.</summary>
  public const double AgricultureThreshold = 0.35;

  /// <summary>Minimum industry potential for industrial selection.</summary>
  public const double IndustryThreshold = 0.35;

  /// <summary>Minimum mining potential for mining selection.</summary>
  public const double MiningThreshold = 0.35;

  /// <summary>
  /// Assigns one role per catalog system. Sol is always <see cref="SystemRole.Capital"/>.
  /// </summary>
  public static IReadOnlyDictionary<string, SystemRole> Assign(
    StarCatalog catalog,
    RouteGraph graph,
    IReadOnlyDictionary<string, SystemProfile> profiles)
  {
    var systems = catalog.All.ToList();
    var roles = CreateBaselineRoles(systems);
    var inhabited = SelectInhabited(systems, profiles);
    AssignRole(roles, inhabited, SystemRole.Inhabited);
    var industrialPool = SelectIndustrial(systems, roles, profiles);
    AssignRole(roles, industrialPool, SystemRole.Industrial);
    EnsureIndustrialFallback(roles, industrialPool, inhabited);
    AssignRole(roles, SelectMining(systems, roles, profiles), SystemRole.Mining);
    AssignRole(roles, SelectTransit(systems, roles, profiles, graph), SystemRole.Transit);
    return roles;
  }

  private static Dictionary<string, SystemRole> CreateBaselineRoles(IReadOnlyList<StarSystem> systems)
  {
    var roles = systems.ToDictionary(s => s.Id.Value, _ => SystemRole.Waypoint, StringComparer.OrdinalIgnoreCase);
    roles["sol"] = SystemRole.Capital;
    return roles;
  }

  private static void AssignRole(Dictionary<string, SystemRole> roles, IEnumerable<StarSystem> systems, SystemRole role)
  {
    foreach (var system in systems)
      roles[system.Id.Value] = role;
  }

  private static List<StarSystem> SelectInhabited(
    IReadOnlyList<StarSystem> systems,
    IReadOnlyDictionary<string, SystemProfile> profiles) =>
    systems
      .Where(s => !IsSol(s))
      .Where(s => profiles[s.Id.Value].Potential.Agriculture >= AgricultureThreshold)
      .OrderByDescending(s => profiles[s.Id.Value].Potential.Agriculture)
      .ThenBy(s => s.Id.Value, StringComparer.Ordinal)
      .Take(TargetInhabited)
      .ToList();

  private static List<StarSystem> SelectIndustrial(
    IReadOnlyList<StarSystem> systems,
    IReadOnlyDictionary<string, SystemRole> roles,
    IReadOnlyDictionary<string, SystemProfile> profiles) =>
    systems
      .Where(s => roles[s.Id.Value] is SystemRole.Inhabited or SystemRole.Capital
        || profiles[s.Id.Value].Potential.Agriculture > 0)
      .Where(s => !IsSol(s))
      .Where(s => profiles[s.Id.Value].Potential.Industry >= IndustryThreshold)
      .Where(s => profiles[s.Id.Value].Potential.Agriculture > 0)
      .OrderByDescending(s => profiles[s.Id.Value].Potential.Industry)
      .ThenBy(s => s.Id.Value, StringComparer.Ordinal)
      .Take(TargetIndustrial)
      .ToList();

  private static void EnsureIndustrialFallback(
    Dictionary<string, SystemRole> roles,
    IReadOnlyList<StarSystem> industrialPool,
    IReadOnlyList<StarSystem> inhabited)
  {
    if (industrialPool.Count == 0 && inhabited.Count > 0)
      roles[inhabited[0].Id.Value] = SystemRole.Industrial;
  }

  private static List<StarSystem> SelectMining(
    IReadOnlyList<StarSystem> systems,
    IReadOnlyDictionary<string, SystemRole> roles,
    IReadOnlyDictionary<string, SystemProfile> profiles) =>
    systems
      .Where(s => roles[s.Id.Value] is SystemRole.Waypoint or SystemRole.Transit)
      .Where(s => profiles[s.Id.Value].Potential.Mining >= MiningThreshold)
      .OrderByDescending(s => profiles[s.Id.Value].Potential.Mining)
      .ThenBy(s => s.Coords.DistanceFromOrigin)
      .ThenBy(s => s.Id.Value, StringComparer.Ordinal)
      .Take(TargetMining)
      .ToList();

  private static List<StarSystem> SelectTransit(
    IReadOnlyList<StarSystem> systems,
    IReadOnlyDictionary<string, SystemRole> roles,
    IReadOnlyDictionary<string, SystemProfile> profiles,
    RouteGraph graph)
  {
    var degree = systems.ToDictionary(
      s => s.Id.Value,
      s => graph.Adjacency.TryGetValue(s.Id.Value, out var edges) ? edges.Count : 0,
      StringComparer.OrdinalIgnoreCase);

    return systems
      .Where(s => roles[s.Id.Value] == SystemRole.Waypoint)
      .Select(s => (System: s, Score: TransitScore(profiles, degree, s)))
      .OrderByDescending(x => x.Score)
      .ThenBy(x => x.System.Id.Value, StringComparer.Ordinal)
      .Take(TargetTransit)
      .Select(x => x.System)
      .ToList();
  }

  private static double TransitScore(
    IReadOnlyDictionary<string, SystemProfile> profiles,
    IReadOnlyDictionary<string, int> degree,
    StarSystem system)
  {
    var industry = profiles[system.Id.Value].Potential.Industry;
    return industry * 100.0 + degree[system.Id.Value] * 2.0;
  }

  private static bool IsSol(StarSystem system) =>
    system.Id.Value.Equals("sol", StringComparison.OrdinalIgnoreCase);

  /// <summary>Compact role census string (C/I/Ind/M/T/W counts).</summary>
  public static string Summarize(IReadOnlyDictionary<string, SystemRole> roles)
  {
    string C(SystemRole r) => roles.Values.Count(v => v == r).ToString();
    return $"C{C(SystemRole.Capital)} I{C(SystemRole.Inhabited)} Ind{C(SystemRole.Industrial)} M{C(SystemRole.Mining)} T{C(SystemRole.Transit)} W{C(SystemRole.Waypoint)}";
  }

  /// <summary>Compact potential hub census from role + potential pairs.</summary>
  public static string SummarizePotentials(
    IEnumerable<(SystemRole Role, SystemEconomicPotential Potential)> hubs)
  {
    var list = hubs as IList<(SystemRole Role, SystemEconomicPotential Potential)> ?? hubs.ToList();
    var mining = list.Count(h => h.Role == SystemRole.Mining);
    var agri = list.Count(h =>
      h.Role is SystemRole.Capital or SystemRole.Inhabited or SystemRole.Industrial);
    var barren = list.Count(h => h.Potential.Agriculture == 0);
    return $"miningHubs={mining} agriHubs={agri} barrenAgri0={barren}";
  }
}
