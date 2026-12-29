import heapq


def min_closed_walk(n: int, roads: list[list[int]]) -> int:
    adj = [[] for _ in range(n)]
    for i, (x, y, w) in enumerate(roads):
        adj[x].append((y, w, i))
        adj[y].append((x, w, i))
    inf = float("inf")
    best = -1
    for skip, (u, v, w) in enumerate(roads):
        dist = [inf] * n
        dist[u] = 0
        heap = [(0, u)]
        while heap:
            d, x = heapq.heappop(heap)
            if d > dist[x]:
                continue
            for y, cost, i in adj[x]:
                if i != skip and d + cost < dist[y]:
                    dist[y] = d + cost
                    heapq.heappush(heap, (dist[y], y))
        way_back = dist[v]
        total = w + way_back
        if way_back < inf and (best == -1 or total < best):
            best = total
    return best
