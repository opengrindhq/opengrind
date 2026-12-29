import heapq


def minimum_time(n: int, edges: list[list[int]], disappear: list[int]) -> list[int]:
    # Wrong on purpose: plain shortest times first, then blank out junctions that were reached too late.
    graph = [[] for _ in range(n)]
    for u, v, length in edges:
        graph[u].append((v, length))
        graph[v].append((u, length))
    unreached = float("inf")
    dist = [unreached] * n
    dist[0] = 0
    heap = [(0, 0)]
    while heap:
        d, u = heapq.heappop(heap)
        if d != dist[u]:
            continue
        for v, length in graph[u]:
            if d + length < dist[v]:
                dist[v] = d + length
                heapq.heappush(heap, (d + length, v))
    return [d if d < unreached and d < disappear[i] else -1 for i, d in enumerate(dist)]
