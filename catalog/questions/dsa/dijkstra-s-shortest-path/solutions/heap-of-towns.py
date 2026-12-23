import heapq


def shortest_distances(vertex_count: int, edges: list[list[int]], source: int) -> list[int]:
    INF = 10**9
    graph = [[] for _ in range(vertex_count)]
    for u, v, w in edges:
        graph[u].append((v, w))
        graph[v].append((u, w))
    dist = [INF] * vertex_count
    dist[source] = 0
    heap = [(0, source)]
    while heap:
        d, u = heapq.heappop(heap)
        # An older entry for this town is still in the heap; a shorter one was already handled.
        if d > dist[u]:
            continue
        for v, w in graph[u]:
            arrival = d + w
            if arrival < dist[v]:
                dist[v] = arrival
                heapq.heappush(heap, (arrival, v))
    return dist
