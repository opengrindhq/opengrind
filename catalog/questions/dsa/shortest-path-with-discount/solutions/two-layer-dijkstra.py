import heapq
import math


def shortest_with_discount(n: int, edges: list[list[int]]) -> int:
    adj = [[] for _ in range(n + 1)]
    for u, v, w in edges:
        adj[u].append((v, w))
    # dist[node][0]: cheapest cost with the coupon unused. dist[node][1]: cheapest cost with it spent.
    dist = [[math.inf, math.inf] for _ in range(n + 1)]
    dist[1][0] = 0
    heap = [(0, 1, 0)]
    while heap:
        d, u, used = heapq.heappop(heap)
        if d > dist[u][used]:
            continue
        for v, w in adj[u]:
            full = d + w
            if full < dist[v][used]:
                dist[v][used] = full
                heapq.heappush(heap, (full, v, used))
            half = d + w // 2
            if used == 0 and half < dist[v][1]:
                dist[v][1] = half
                heapq.heappush(heap, (half, v, 1))
    return int(min(dist[n]))
