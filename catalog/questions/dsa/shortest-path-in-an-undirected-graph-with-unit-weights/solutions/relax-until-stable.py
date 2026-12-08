def shortest_distances(n: int, edges: list[list[int]]) -> list[int]:
    INF = float("inf")
    dist = [INF] * n
    dist[0] = 0
    changed = True
    while changed:
        changed = False
        for u, v in edges:
            if dist[u] + 1 < dist[v]:
                dist[v] = dist[u] + 1
                changed = True
            if dist[v] + 1 < dist[u]:
                dist[u] = dist[v] + 1
                changed = True
    return [d if d != INF else -1 for d in dist]
