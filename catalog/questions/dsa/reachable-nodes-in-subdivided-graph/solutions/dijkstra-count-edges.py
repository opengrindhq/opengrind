import heapq


def reachable_nodes(edges, max_moves, n):
    INF = float("inf")
    adj = [[] for _ in range(n)]
    for u, v, cnt in edges:
        adj[u].append((v, cnt + 1))  # crossing an edge takes cnt + 1 steps through its chain
        adj[v].append((u, cnt + 1))
    dist = [INF] * n
    dist[0] = 0
    heap = [(0, 0)]
    while heap:
        d, node = heapq.heappop(heap)
        if d > dist[node]:
            continue  # out of date: a shorter route to this node was found after the push
        for nxt, steps in adj[node]:
            arrival = d + steps
            if arrival < dist[nxt]:
                dist[nxt] = arrival
                heapq.heappush(heap, (arrival, nxt))
    reachable = sum(1 for d in dist if d <= max_moves)
    for u, v, cnt in edges:
        # Each end walks into the chain with the steps it has left, and there are only cnt new nodes.
        left_u = max(0, max_moves - dist[u])
        left_v = max(0, max_moves - dist[v])
        from_u = min(cnt, left_u)
        from_v = min(cnt, left_v)
        added = min(cnt, from_u + from_v)
        reachable += added
    return reachable
