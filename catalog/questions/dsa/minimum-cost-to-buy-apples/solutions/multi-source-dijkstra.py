import heapq


def min_cost_from_each_city(n: int, roads: list[list[int]], apple_cost: list[int], k: int) -> list[int]:
    adj = [[] for _ in range(n)]
    for u, v, w in roads:
        cost = (k + 1) * w
        adj[u].append((v, cost))
        adj[v].append((u, cost))
    dist = list(apple_cost)
    heap = [(dist[i], i) for i in range(n)]
    heapq.heapify(heap)
    while heap:
        d, u = heapq.heappop(heap)
        if d > dist[u]:
            continue
        for v, cost in adj[u]:
            total = d + cost
            if total < dist[v]:
                dist[v] = total
                heapq.heappush(heap, (total, v))
    return dist
