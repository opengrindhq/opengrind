import heapq


def min_cost(cost: list[int], roads: list[int], src: int, dst: int) -> int:
    n = len(cost)
    adj = [[] for _ in range(n)]
    for k in range(0, len(roads), 3):
        a, b, toll = roads[k], roads[k + 1], roads[k + 2]
        adj[a].append((b, toll))
        adj[b].append((a, toll))
    # phase 0: pass unused; 1: pass used on the step into this city, so leaving it costs double; 2: pass spent
    best = [[float('inf')] * 3 for _ in range(n)]
    best[src][0] = 0
    heap = [(0, src, 0)]
    while heap:
        d, u, phase = heapq.heappop(heap)
        if d > best[u][phase]:
            continue
        if u == dst:
            return d
        for v, toll in adj[u]:
            if phase == 0:
                options = [(0, d + cost[u] + toll), (1, d + toll)]
            elif phase == 1:
                options = [(2, d + 2 * cost[u] + toll)]
            else:
                options = [(2, d + cost[u] + toll)]
            for nxt, nd in options:
                if nd < best[v][nxt]:
                    best[v][nxt] = nd
                    heapq.heappush(heap, (nd, v, nxt))
    return -1
