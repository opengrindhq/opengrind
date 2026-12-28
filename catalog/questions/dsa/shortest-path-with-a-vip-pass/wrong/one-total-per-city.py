import heapq


def min_cost(cost: list[int], roads: list[int], src: int, dst: int) -> int:
    # Wrong on purpose: each city keeps one total, the smallest, whatever the state of the pass.
    n = len(cost)
    names = ['unused', 'just used', 'spent']
    adj = [[] for _ in range(n)]
    for a, b, toll in zip(roads[::3], roads[1::3], roads[2::3]):
        adj[a].append((b, toll))
        adj[b].append((a, toll))
    inf = float('inf')
    kept = [inf] * n
    state = ['–'] * n
    lost = ['–'] * n
    kept[src] = 0
    state[src] = names[0]
    heap = [(0, src, 0)]
    while heap:
        d, u, phase = heapq.heappop(heap)
        if d > kept[u]:
            continue
        if u == dst:
            return d
        if phase == 0:
            moves = [(0, cost[u]), (1, 0)]
        elif phase == 1:
            moves = [(2, 2 * cost[u])]
        else:
            moves = [(2, cost[u])]
        for v, toll in adj[u]:
            for nxt, leave in moves:
                nd = d + leave + toll
                if nd < kept[v]:
                    if kept[v] < inf:
                        lost[v] = str(kept[v]) + ', ' + state[v]
                    kept[v] = nd
                    state[v] = names[nxt]
                    heapq.heappush(heap, (nd, v, nxt))
    return -1
