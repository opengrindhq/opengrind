def shortest_distances(vertex_count: int, edges: list[list[int]], source: int) -> list[int]:
    INF = 10**9
    graph = [[] for _ in range(vertex_count)]
    for u, v, w in edges:
        graph[u].append((v, w))
        graph[v].append((u, w))
    dist = [INF] * vertex_count
    dist[source] = 0
    done = [False] * vertex_count
    for _ in range(vertex_count):
        # Pick the nearest town not yet finished. Scanning every town each step is the slow part.
        u = -1
        for x in range(vertex_count):
            if not done[x] and dist[x] < INF and (u == -1 or dist[x] < dist[u]):
                u = x
        if u == -1:
            break
        done[u] = True
        for v, w in graph[u]:
            arrival = dist[u] + w
            if arrival < dist[v]:
                dist[v] = arrival
    return dist
