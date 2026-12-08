import heapq
import math


def shortest_with_discount(n: int, edges: list[list[int]]) -> int:
    def cheapest(changed: int) -> float:
        # Plain cheapest route from node 1 to node n, with the edge at index changed halved.
        adj = [[] for _ in range(n + 1)]
        for i, (u, v, w) in enumerate(edges):
            adj[u].append((v, w // 2 if i == changed else w))
        dist = [math.inf] * (n + 1)
        dist[1] = 0
        heap = [(0, 1)]
        while heap:
            d, u = heapq.heappop(heap)
            if d > dist[u]:
                continue
            for v, w in adj[u]:
                if d + w < dist[v]:
                    dist[v] = d + w
                    heapq.heappush(heap, (d + w, v))
        return dist[n]

    # index -1 never matches, so it is the walk with no coupon at all.
    return int(min(cheapest(i) for i in range(-1, len(edges))))
