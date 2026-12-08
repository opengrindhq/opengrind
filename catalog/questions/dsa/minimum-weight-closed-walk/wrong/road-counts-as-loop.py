import heapq


def min_closed_walk(n: int, roads: list[list[int]]) -> int:
    # Wrong on purpose: the road being tested stays in the search, so it can serve as its own way back.
    adj = [[] for _ in range(n)]
    for x, y, w in roads:
        adj[x].append((y, w))
        adj[y].append((x, w))
    inf = 10 ** 18
    best = -1
    for u, v, w in roads:
        dist = [inf] * n
        dist[u] = 0
        heap = [(0, u)]
        while heap:
            d, x = heapq.heappop(heap)
            if d > dist[x]:
                continue
            for y, cost in adj[x]:
                if d + cost < dist[y]:
                    dist[y] = d + cost
                    heapq.heappush(heap, (dist[y], y))
        if dist[v] < inf:
            total = w + dist[v]
            if best == -1 or total < best:
                best = total
    return best
