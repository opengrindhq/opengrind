from collections import deque


def shortest_distances(vertex_count: int, edges: list[list[int]], source: int) -> list[int]:
    # Wrong on purpose: counts how many roads are taken and ignores the minutes on them.
    INF = 10**9
    graph = [[] for _ in range(vertex_count)]
    for u, v, _ in edges:
        graph[u].append(v)
        graph[v].append(u)
    dist = [INF] * vertex_count
    dist[source] = 0
    queue = deque([source])
    while queue:
        u = queue.popleft()
        for v in graph[u]:
            if dist[v] == INF:
                dist[v] = dist[u] + 1
                queue.append(v)
    return dist
