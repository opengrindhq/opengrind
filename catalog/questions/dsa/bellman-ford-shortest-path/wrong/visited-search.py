import heapq


def shortest_distances(vertex_count: int, edges: list[list[int]], source: int) -> list[int]:
    # Wrong on purpose: a city is finished the first time it is taken off the queue, so a later negative route is missed.
    INF = 10**9
    graph = [[] for _ in range(vertex_count)]
    for u, v, w in edges:
        graph[u].append((v, w))
    dist = [INF] * vertex_count
    dist[source] = 0
    done = [False] * vertex_count
    heap = [(0, source)]
    while heap:
        d, u = heapq.heappop(heap)
        if done[u]:
            continue
        done[u] = True
        for v, w in graph[u]:
            if not done[v] and d + w < dist[v]:
                dist[v] = d + w
                heapq.heappush(heap, (dist[v], v))
    return dist
