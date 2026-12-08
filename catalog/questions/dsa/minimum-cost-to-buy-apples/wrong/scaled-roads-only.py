import heapq


def min_cost_from_each_city(n: int, roads: list[list[int]], apple_cost: list[int], k: int) -> list[int]:
    # Wrong on purpose: each road costs only k times its price, so the normal trip out is never paid.
    adj = [[] for _ in range(n)]
    for u, v, w in roads:
        adj[u].append((v, k * w))
        adj[v].append((u, k * w))
    dist = list(apple_cost)
    heap = [(dist[i], i) for i in range(n)]
    heapq.heapify(heap)
    while heap:
        d, u = heapq.heappop(heap)
        if d > dist[u]:
            continue
        for v, cost in adj[u]:
            if d + cost < dist[v]:
                dist[v] = d + cost
                heapq.heappush(heap, (dist[v], v))
    return dist
