import heapq
import math


def shortest_with_discount(n: int, edges: list[list[int]]) -> int:
    def cheapest(prices: list[int]) -> float:
        # Plain cheapest route from node 1 to node n, where edge i costs prices[i].
        adj = [[] for _ in range(n + 1)]
        for (a, b, _), price in zip(edges, prices):
            adj[a].append((b, price))
        dist = [math.inf] * (n + 1)
        dist[1] = 0
        heap = [(0, 1)]
        while heap:
            d, a = heapq.heappop(heap)
            if d > dist[a]:
                continue
            for b, price in adj[a]:
                if d + price < dist[b]:
                    dist[b] = d + price
                    heapq.heappush(heap, (d + price, b))
        return dist[n]

    prices = [edge[2] for edge in edges]
    # First the walk that uses no coupon at all.
    best = cheapest(prices)
    for i in range(len(edges)):
        u, v, w = edges[i]
        half = w // 2
        prices[i] = half
        cost = cheapest(prices)
        best = min(best, cost)
        prices[i] = w
    return int(best)
