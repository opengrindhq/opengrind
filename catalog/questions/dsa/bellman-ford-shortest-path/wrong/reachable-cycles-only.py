def shortest_distances(vertex_count: int, edges: list[list[int]], source: int) -> list[int]:
    # Wrong on purpose: only cities the source can reach are checked for a negative loop.
    INF = 10**9
    dist = [INF] * vertex_count
    dist[source] = 0
    for _ in range(vertex_count - 1):
        for u, v, w in edges:
            if dist[u] != INF and dist[u] + w < dist[v]:
                dist[v] = dist[u] + w
    for u, v, w in edges:
        if dist[u] != INF and dist[u] + w < dist[v]:
            return [-1]
    return dist
