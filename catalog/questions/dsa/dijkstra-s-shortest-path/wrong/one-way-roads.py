import heapq


def shortest_distances(vertex_count: int, edges: list[list[int]], source: int) -> list[int]:
    # Wrong on purpose: each road is kept only in its listed direction, so the far end can't be walked back.
    INF = 10**9
    graph = [[] for _ in range(vertex_count)]
    for u, v, w in edges:
        graph[u].append((v, w))
    dist = [INF] * vertex_count
    dist[source] = 0
    heap = [(0, source)]
    while heap:
        d, u = heapq.heappop(heap)
        if d > dist[u]:
            continue
        for v, w in graph[u]:
            if d + w < dist[v]:
                dist[v] = d + w
                heapq.heappush(heap, (dist[v], v))
    return dist
