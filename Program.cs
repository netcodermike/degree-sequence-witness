using System.Text.Json;

try
{
    if (args.Length != 1) throw new ArgumentException("Pass one JSON input file");
    using var data = JsonDocument.Parse(File.ReadAllText(args[0]));
    Console.WriteLine(JsonSerializer.Serialize(Analyze(data.RootElement)));
    return 0;
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException or FormatException
                               or ArgumentException or InvalidOperationException
                               or KeyNotFoundException or ArithmeticException or IndexOutOfRangeException)
{
    Console.Error.WriteLine(error.Message);
    return 2;
}

static object Analyze(JsonElement input)
{
    int[] degrees = input.GetProperty("degrees").EnumerateArray()
        .Select(value => value.GetInt32()).ToArray();
    int vertexCount = degrees.Length;
    if (degrees.Any(degree => degree < 0))
        throw new ArgumentException("Degrees must be nonnegative integers.");
    if (degrees.Any(degree => degree >= vertexCount))
        return Rejection(vertexCount, "degree_exceeds_maximum");
    if (degrees.Sum(degree => (long)degree) % 2 != 0)
        return Rejection(vertexCount, "odd_degree_sum");

    var pending = new PriorityQueue<(int Vertex, int Degree), (int NegativeDegree, int Vertex)>();
    for (int vertex = 0; vertex < vertexCount; vertex++)
        if (degrees[vertex] > 0) pending.Enqueue((vertex, degrees[vertex]), (-degrees[vertex], vertex));
    var edges = new List<(int U, int V)>();
    var reducedNeighbors = new List<(int Vertex, int Degree)>();
    while (pending.TryDequeue(out var current, out _))
    {
        if (current.Degree > pending.Count)
            return Rejection(vertexCount, "insufficient_remaining_neighbors");

        reducedNeighbors.Clear();
        for (int index = 0; index < current.Degree; index++)
        {
            var neighbor = pending.Dequeue();
            edges.Add((Math.Min(current.Vertex, neighbor.Vertex), Math.Max(current.Vertex, neighbor.Vertex)));
            if (neighbor.Degree > 1) reducedNeighbors.Add((neighbor.Vertex, neighbor.Degree - 1));
        }
        foreach (var neighbor in reducedNeighbors)
            pending.Enqueue(neighbor, (-neighbor.Degree, neighbor.Vertex));
    }

    var sortedEdges = edges.OrderBy(edge => edge.U).ThenBy(edge => edge.V)
        .Select(edge => new { u = edge.U, v = edge.V }).ToArray();
    if (input.TryGetProperty("include_components", out var includeComponents) && includeComponents.GetBoolean())
        return new { vertex_count = vertexCount, graphical = true, reason = (string?)null, edge_count = edges.Count,
                     edges = sortedEdges, components = Components(vertexCount, edges) };
    return new
    {
        vertex_count = vertexCount, graphical = true, reason = (string?)null, edge_count = edges.Count,
        edges = sortedEdges,
    };
}

static List<List<int>> Components(int vertexCount, List<(int U, int V)> edges)
{
    var neighbors = new List<int>?[vertexCount];
    foreach (var (left, right) in edges)
    {
        (neighbors[left] ??= []).Add(right);
        (neighbors[right] ??= []).Add(left);
    }
    var components = new List<List<int>>();
    var visited = new bool[vertexCount];
    var queue = new Queue<int>();
    for (int vertex = 0; vertex < vertexCount; vertex++)
    {
        if (visited[vertex]) continue;
        var component = new List<int>();
        components.Add(component);
        visited[vertex] = true;
        queue.Enqueue(vertex);
        while (queue.TryDequeue(out int current))
        {
            component.Add(current);
            if (neighbors[current] is not { } adjacent) continue;
            foreach (int neighbor in adjacent)
            {
                if (visited[neighbor]) continue;
                visited[neighbor] = true;
                queue.Enqueue(neighbor);
            }
        }
        component.Sort();
    }
    return components;
}

static object Rejection(int vertexCount, string reason) =>
    new { vertex_count = vertexCount, graphical = false, reason, edge_count = 0, edges = Array.Empty<object>() };
