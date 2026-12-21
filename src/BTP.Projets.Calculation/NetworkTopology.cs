namespace BTP.Projets.Calculation;

/// <summary>
/// A network junction. Altitude is expressed in metres above the project's
/// chosen elevation datum; the datum itself is managed by the caller.
/// </summary>
public sealed record NetworkNode(string Id, double ElevationM);

/// <summary>
/// A directed pipe segment from its upstream node to its downstream node.
/// Pipe geometry uses the same SI properties as the Darcy-Weisbach calculator.
/// </summary>
public sealed record NetworkSegment(
    string Id,
    string UpstreamNodeId,
    string DownstreamNodeId,
    PipeProperties Pipe);

/// <summary>
/// A candidate ramified network. This model does not define a source,
/// operating regime, nodal demand, or flow direction convention.
/// </summary>
public sealed record NetworkModel(
    IReadOnlyCollection<NetworkNode> Nodes,
    IReadOnlyCollection<NetworkSegment> Segments);

/// <summary>A single structural validation finding.</summary>
public sealed record NetworkValidationIssue(string Code, string Message);

/// <summary>Structural validation result for a network model.</summary>
public sealed record NetworkValidationResult(IReadOnlyList<NetworkValidationIssue> Issues)
{
    public bool IsValid => Issues.Count == 0;
}

/// <summary>
/// Validates the undirected topology of a candidate ramified network.
/// A valid model is non-empty, connected, and acyclic, with valid unique
/// identifiers and segment endpoints. Segment direction is preserved but
/// is not interpreted hydraulically by this validator.
/// </summary>
public static class NetworkTopologyValidator
{
    public static NetworkValidationResult Validate(NetworkModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(model.Nodes);
        ArgumentNullException.ThrowIfNull(model.Segments);

        var issues = new List<NetworkValidationIssue>();
        if (model.Nodes.Count == 0)
        {
            issues.Add(new("NET001", "Le réseau doit contenir au moins un nœud."));
        }

        var nodesById = new Dictionary<string, NetworkNode>(StringComparer.Ordinal);
        foreach (var node in model.Nodes)
        {
            if (node is null)
            {
                issues.Add(new("NET002", "La collection contient un nœud nul."));
                continue;
            }

            if (string.IsNullOrWhiteSpace(node.Id))
            {
                issues.Add(new("NET003", "Un identifiant de nœud est vide."));
                continue;
            }

            if (!double.IsFinite(node.ElevationM))
            {
                issues.Add(new("NET004", $"L'altitude du nœud '{node.Id}' doit être finie."));
            }

            if (!nodesById.TryAdd(node.Id, node))
            {
                issues.Add(new("NET005", $"Identifiant de nœud dupliqué : '{node.Id}'."));
            }
        }

        var segmentIds = new HashSet<string>(StringComparer.Ordinal);
        var edges = new HashSet<(string First, string Second)>();
        var parent = nodesById.Keys.ToDictionary(id => id, id => id, StringComparer.Ordinal);
        var rank = nodesById.Keys.ToDictionary(id => id, _ => 0, StringComparer.Ordinal);
        var degree = nodesById.Keys.ToDictionary(id => id, _ => 0, StringComparer.Ordinal);

        foreach (var segment in model.Segments)
        {
            if (segment is null)
            {
                issues.Add(new("NET006", "La collection contient un tronçon nul."));
                continue;
            }

            if (string.IsNullOrWhiteSpace(segment.Id))
            {
                issues.Add(new("NET007", "Un identifiant de tronçon est vide."));
            }
            else if (!segmentIds.Add(segment.Id))
            {
                issues.Add(new("NET008", $"Identifiant de tronçon dupliqué : '{segment.Id}'."));
            }

            if (string.IsNullOrWhiteSpace(segment.UpstreamNodeId)
                || !nodesById.ContainsKey(segment.UpstreamNodeId))
            {
                issues.Add(new("NET009",
                    $"Le nœud amont '{segment.UpstreamNodeId}' du tronçon '{segment.Id}' est introuvable."));
            }

            if (string.IsNullOrWhiteSpace(segment.DownstreamNodeId)
                || !nodesById.ContainsKey(segment.DownstreamNodeId))
            {
                issues.Add(new("NET010",
                    $"Le nœud aval '{segment.DownstreamNodeId}' du tronçon '{segment.Id}' est introuvable."));
            }

            if (segment.Pipe is null)
            {
                issues.Add(new("NET011", $"Le tronçon '{segment.Id}' ne possède pas de géométrie de conduite."));
            }

            if (string.IsNullOrWhiteSpace(segment.UpstreamNodeId)
                || string.IsNullOrWhiteSpace(segment.DownstreamNodeId)
                || !nodesById.ContainsKey(segment.UpstreamNodeId)
                || !nodesById.ContainsKey(segment.DownstreamNodeId))
            {
                continue;
            }

            var upstream = segment.UpstreamNodeId;
            var downstream = segment.DownstreamNodeId;
            if (StringComparer.Ordinal.Equals(upstream, downstream))
            {
                issues.Add(new("NET012", $"Le tronçon '{segment.Id}' relie un nœud à lui-même."));
                continue;
            }

            var edge = StringComparer.Ordinal.Compare(upstream, downstream) < 0
                ? (upstream, downstream)
                : (downstream, upstream);
            if (!edges.Add(edge))
            {
                issues.Add(new("NET013",
                    $"Plusieurs tronçons relient la même paire de nœuds '{edge.Item1}' et '{edge.Item2}'."));
                continue;
            }

            degree[upstream]++;
            degree[downstream]++;

            var rootUpstream = Find(parent, upstream);
            var rootDownstream = Find(parent, downstream);
            if (StringComparer.Ordinal.Equals(rootUpstream, rootDownstream))
            {
                issues.Add(new("NET014", $"Le tronçon '{segment.Id}' crée un cycle."));
            }
            else
            {
                Union(parent, rank, rootUpstream, rootDownstream);
            }
        }

        foreach (var nodeId in degree.Where(pair => pair.Value == 0).Select(pair => pair.Key))
        {
            issues.Add(new("NET015", $"Le nœud '{nodeId}' est isolé."));
        }

        if (nodesById.Count > 0)
        {
            var components = nodesById.Keys.Select(id => Find(parent, id))
                .Distinct(StringComparer.Ordinal).Count();
            if (components > 1)
            {
                issues.Add(new("NET016",
                    $"Le réseau comporte {components} composantes connexes au lieu d'une."));
            }
        }

        return new NetworkValidationResult(issues);
    }

    private static string Find(Dictionary<string, string> parent, string item)
    {
        var root = item;
        while (!StringComparer.Ordinal.Equals(parent[root], root))
        {
            root = parent[root];
        }

        while (!StringComparer.Ordinal.Equals(parent[item], item))
        {
            var next = parent[item];
            parent[item] = root;
            item = next;
        }

        return root;
    }

    private static void Union(
        Dictionary<string, string> parent,
        Dictionary<string, int> rank,
        string first,
        string second)
    {
        if (rank[first] < rank[second])
        {
            parent[first] = second;
        }
        else if (rank[first] > rank[second])
        {
            parent[second] = first;
        }
        else
        {
            parent[second] = first;
            rank[first]++;
        }
    }
}
