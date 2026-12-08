import heapq


def reachable_nodes(edges, max_moves, n):
    adj = [[] for _ in range(n)]
    for u, v, cnt in edges:
        adj[u].append((v, cnt + 1))  # crossing an edge takes cnt + 1 steps through its chain
        adj[v].append((u, cnt + 1))
    dist = [float("inf")] * n
    dist[0] = 0
    heap = [(0, 0)]
    while heap:
        d, u = heapq.heappop(heap)
        if d > dist[u]:
            continue
        for v, w in adj[u]:
            if d + w < dist[v]:
                dist[v] = d + w
                heapq.heappush(heap, (d + w, v))
    reachable = sum(1 for d in dist if d <= max_moves)
    for u, v, cnt in edges:
        # The chain's new nodes are reached from both ends, and there are only cnt of them.
        from_u = max(0, max_moves - dist[u])
        from_v = max(0, max_moves - dist[v])
        reachable += min(cnt, from_u + from_v)
    return reachable
