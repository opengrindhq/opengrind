def shortest_dag_distances(n: int, edges: list[list[int]]) -> list[int]:
    # Wrong on purpose: vertices are processed by number, not in an order where every edge points forward.
    adj = [[] for _ in range(n)]
    for u, v, w in edges:
        adj[u].append((v, w))
    dist = [-1] * n
    dist[0] = 0
    for v in range(n):
        if dist[v] == -1:
            continue
        for to, w in adj[v]:
            candidate = dist[v] + w
            if dist[to] == -1 or candidate < dist[to]:
                dist[to] = candidate
    return dist
