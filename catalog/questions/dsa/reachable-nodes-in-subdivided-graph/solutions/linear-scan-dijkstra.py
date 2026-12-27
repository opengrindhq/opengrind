def reachable_nodes(edges, max_moves, n):
    INF = float("inf")
    adj = [[] for _ in range(n)]
    for u, v, cnt in edges:
        adj[u].append((v, cnt + 1))  # crossing an edge takes cnt + 1 steps through its chain
        adj[v].append((u, cnt + 1))
    dist = [INF] * n
    dist[0] = 0
    done = [False] * n
    for _ in range(n):
        # Pick the closest node not yet settled by scanning them all.
        node = -1
        for i in range(n):
            if not done[i] and dist[i] < INF and (node == -1 or dist[i] < dist[node]):
                node = i
        if node == -1:
            break
        done[node] = True
        for nxt, steps in adj[node]:
            arrival = dist[node] + steps
            if arrival < dist[nxt]:
                dist[nxt] = arrival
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
