import heapq


def min_cost(cost: list[int], roads: list[int], src: int, dst: int) -> int:
    # Wrong on purpose: the pass makes the city being left free, but the city after the pass step is never doubled.
    n = len(cost)
    adj = [[] for _ in range(n)]
    for k in range(0, len(roads), 3):
        a, b, toll = roads[k], roads[k + 1], roads[k + 2]
        adj[a].append((b, toll))
        adj[b].append((a, toll))
    best = [[float('inf'), float('inf')] for _ in range(n)]
    best[src][0] = 0
    heap = [(0, src, 0)]
    while heap:
        d, u, used = heapq.heappop(heap)
        if d > best[u][used]:
            continue
        if u == dst:
            return d
        for v, toll in adj[u]:
            options = [(used, d + cost[u] + toll)]
            if not used:
                options.append((1, d + toll))
            for nxt, nd in options:
                if nd < best[v][nxt]:
                    best[v][nxt] = nd
                    heapq.heappush(heap, (nd, v, nxt))
    return -1
