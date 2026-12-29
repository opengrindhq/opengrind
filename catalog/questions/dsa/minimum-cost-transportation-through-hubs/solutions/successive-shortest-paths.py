from collections import deque


def min_transport_cost(supply, demand, hub_capacity, to_hub, from_hub):
    n, h, m = len(supply), len(hub_capacity), len(demand)
    N = 2 + n + 2 * h + m
    S, T = 0, N - 1
    BIG, INF = 10**15, float("inf")
    # Every link as (from, to, room, cost). Node 0 is the source, then suppliers, hubs in, hubs out, destinations, sink.
    links = [(S, 1 + i, supply[i], 0) for i in range(n)]
    links += [(1 + i, 1 + n + j, BIG, to_hub[i][j]) for i in range(n) for j in range(h)]
    links += [(1 + n + j, 1 + n + h + j, hub_capacity[j], 0) for j in range(h)]
    links += [(1 + n + h + j, 1 + n + 2 * h + k, BIG, from_hub[j][k]) for j in range(h) for k in range(m)]
    links += [(1 + n + 2 * h + k, T, demand[k], 0) for k in range(m)]

    # graph[u] holds [to, position of the opposite link, room left, cost]. The opposite link starts with no room.
    graph = [[] for _ in range(N)]
    for u, v, room, cost in links:
        graph[u].append([v, len(graph[v]), room, cost])
        graph[v].append([u, len(graph[u]) - 1, 0, -cost])

    need, flow, total = sum(demand), 0, 0
    while flow < need:
        # Bellman-Ford with a queue: dist[v] is the least cost found to reach v, and prev[v] the link that reached it.
        dist, prev = {S: 0}, {}
        queue, waiting = deque([S]), {S}
        while queue:
            u = queue.popleft()
            waiting.remove(u)
            closer = {e[0]: e for e in graph[u] if e[2] > 0 and dist[u] + e[3] < dist.get(e[0], INF)}
            dist.update({v: dist[u] + e[3] for v, e in closer.items()})
            prev.update(closer)
            queue += [v for v in closer if v not in waiting]
            waiting.update(closer)
        price = dist.get(T, INF)
        if price == INF:
            break

        # Walk the route back from the sink, then send what its tightest link allows.
        route, v = [], T
        while v != S:
            route.append(prev[v])
            v = graph[v][prev[v][1]][0]
        push = min(need - flow, min(e[2] for e in route))
        for e in route:
            e[2] -= push
            graph[e[0]][e[1]][2] += push
        flow += push
        total += push * price
    return total if flow == need else -1
