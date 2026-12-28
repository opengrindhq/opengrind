import heapq


def min_cost(cost: list[int], roads: list[int], src: int, dst: int) -> int:
    n = len(cost)
    adj = [[] for _ in range(n)]
    for a, b, toll in zip(roads[::3], roads[1::3], roads[2::3]):
        adj[a].append((b, toll))
        adj[b].append((a, toll))
    # phase 0: pass unused; 1: just used, on the step into this city, so leaving it costs double; 2: pass spent
    best = [[float('inf')] * 3 for _ in range(n)]
    best[src][0] = 0
    heap = [(0, src, 0)]
    while heap:
        d, u, phase = heapq.heappop(heap)
        if d > best[u][phase]:
            continue
        if u == dst:
            return d
        # each move: the phase in the next city, and what leaving this one costs
        if phase == 0:
            moves = [(0, cost[u]), (1, 0)]
        elif phase == 1:
            moves = [(2, 2 * cost[u])]
        else:
            moves = [(2, cost[u])]
        for v, toll in adj[u]:
            for nxt, leave in moves:
                nd = d + leave + toll
                if nd < best[v][nxt]:
                    best[v][nxt] = nd
                    heapq.heappush(heap, (nd, v, nxt))
    return -1
