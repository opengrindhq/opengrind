def shortest_dag_distances(n: int, edges: list[list[int]]) -> list[int]:
    # Relax every edge in the order given, and repeat until no distance changes.
    dist = [-1] * n
    dist[0] = 0
    changed = True
    while changed:
        changed = False
        for u, v, w in edges:
            if dist[u] != -1 and (dist[v] == -1 or dist[u] + w < dist[v]):
                dist[v] = dist[u] + w
                changed = True
    return dist
