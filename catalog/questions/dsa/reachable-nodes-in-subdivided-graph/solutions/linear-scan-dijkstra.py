def reachable_nodes(edges, max_moves, n):
    adj = [[] for _ in range(n)]
    for u, v, cnt in edges:
        adj[u].append((v, cnt + 1))
        adj[v].append((u, cnt + 1))
    dist = [float("inf")] * n
    dist[0] = 0
    done = [False] * n
    for _ in range(n):
        # Pick the closest node not yet settled by scanning them all.
        u = -1
        for i in range(n):
            if not done[i] and dist[i] < float("inf") and (u == -1 or dist[i] < dist[u]):
                u = i
        if u == -1:
            break
        done[u] = True
        for v, w in adj[u]:
            if dist[u] + w < dist[v]:
                dist[v] = dist[u] + w
    reachable = sum(1 for d in dist if d <= max_moves)
    for u, v, cnt in edges:
        from_u = max(0, max_moves - dist[u])
        from_v = max(0, max_moves - dist[v])
        reachable += min(cnt, from_u + from_v)
    return reachable
