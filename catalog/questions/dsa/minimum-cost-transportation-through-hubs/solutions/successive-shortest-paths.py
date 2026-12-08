from collections import deque


def min_transport_cost(supply, demand, hub_capacity, to_hub, from_hub):
    n, h, m = len(supply), len(hub_capacity), len(demand)
    N = 2 + n + 2 * h + m
    S, T = 0, N - 1
    BIG, INF = 10**15, 10**18
    graph = [[] for _ in range(N)]

    def add(u, v, cap, cost):
        graph[u].append([v, len(graph[v]), cap, cost])
        graph[v].append([u, len(graph[u]) - 1, 0, -cost])

    for i in range(n):
        add(S, 1 + i, supply[i], 0)
        for j in range(h):
            add(1 + i, 1 + n + j, BIG, to_hub[i][j])
    for j in range(h):
        add(1 + n + j, 1 + n + h + j, hub_capacity[j], 0)
        for k in range(m):
            add(1 + n + h + j, 1 + n + 2 * h + k, BIG, from_hub[j][k])
    for k in range(m):
        add(1 + n + 2 * h + k, T, demand[k], 0)

    need, flow, total = sum(demand), 0, 0
    while flow < need:
        dist = [INF] * N
        prev = [None] * N
        inq = [False] * N
        dist[S] = 0
        q = deque([S])
        inq[S] = True
        while q:
            u = q.popleft()
            inq[u] = False
            for ei, (v, _, cap, cost) in enumerate(graph[u]):
                if cap > 0 and dist[u] + cost < dist[v]:
                    dist[v] = dist[u] + cost
                    prev[v] = (u, ei)
                    if not inq[v]:
                        inq[v] = True
                        q.append(v)
        if dist[T] == INF:
            break
        d, v = need - flow, T
        while v != S:
            u, ei = prev[v]
            d = min(d, graph[u][ei][2])
            v = u
        v = T
        while v != S:
            u, ei = prev[v]
            e = graph[u][ei]
            e[2] -= d
            graph[v][e[1]][2] += d
            v = u
        flow += d
        total += d * dist[T]
    return total if flow == need else -1
