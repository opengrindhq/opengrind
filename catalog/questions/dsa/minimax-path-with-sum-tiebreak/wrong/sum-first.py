import heapq


def minimax_path(n: int, edges: list[list[int]], source: int, destination: int) -> list[int]:
    # Wrong on purpose: find the route with the smallest total first, then report its largest edge.
    graph = [[] for _ in range(n)]
    for u, v, w in edges:
        graph[u].append((v, w))
        graph[v].append((u, w))
    dist = [None] * n
    parent = [-1] * n
    dist[source] = 0
    heap = [(0, source)]
    while heap:
        d, u = heapq.heappop(heap)
        if d != dist[u]:
            continue
        for v, w in graph[u]:
            if dist[v] is None or d + w < dist[v]:
                dist[v] = d + w
                parent[v] = u
                heapq.heappush(heap, (dist[v], v))
    if dist[destination] is None:
        return []
    path = []
    v = destination
    while v != -1:
        path.append(v)
        v = parent[v]
    path.reverse()
    top = 0
    for a, b in zip(path, path[1:]):
        top = max(top, min(w for x, w in graph[a] if x == b))
    return [top, dist[destination]] + path
