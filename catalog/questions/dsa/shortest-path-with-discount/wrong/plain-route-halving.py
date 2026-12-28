import heapq
import math


def shortest_with_discount(n: int, edges: list[list[int]]) -> int:
    # Wrong on purpose: take the cheapest plain route, then halve one edge on that route only.
    adj = [[] for _ in range(n + 1)]
    for u, v, w in edges:
        adj[u].append((v, w))
    dist = [math.inf] * (n + 1)
    prev = [None] * (n + 1)
    dist[1] = 0
    heap = [(0, 1)]
    while heap:
        d, u = heapq.heappop(heap)
        if d > dist[u]:
            continue
        for v, w in adj[u]:
            if d + w < dist[v]:
                dist[v] = d + w
                prev[v] = (u, w)
                heapq.heappush(heap, (d + w, v))
    best = dist[n]
    v = n
    while v != 1:
        u, w = prev[v]
        cost = dist[n] - w + w // 2
        best = min(best, cost)
        v = u
    return int(best)
