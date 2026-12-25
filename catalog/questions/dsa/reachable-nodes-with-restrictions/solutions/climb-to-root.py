def reachable_nodes(n, edges, restricted):
    blocked = set(restricted)
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    # Find each node's parent with a search from node 0.
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    queue = [0]
    for node in queue:
        for nxt in adj[node]:
            if not seen[nxt]:
                seen[nxt] = True
                parent[nxt] = node
                queue.append(nxt)

    count = 0
    for v in range(n):
        # v is reachable when neither v nor any node above it is blocked.
        # path holds the nodes checked on this climb.
        u, clear, path = v, True, []
        while u != -1:
            path.append(u)
            if u in blocked:
                clear = False
                break
            u = parent[u]
        if clear:
            count += 1
    return count
