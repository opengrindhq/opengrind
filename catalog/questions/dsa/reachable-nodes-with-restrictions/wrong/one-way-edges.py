def reachable_nodes(n, edges, restricted):
    # Wrong on purpose: each edge is only followed in the direction it is written.
    blocked = [False] * n
    for r in restricted:
        blocked[r] = True

    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)

    seen = [False] * n
    seen[0] = True
    stack = [0]
    count = 0
    while stack:
        node = stack.pop()
        count += 1
        for nxt in adj[node]:
            if not seen[nxt] and not blocked[nxt]:
                seen[nxt] = True
                stack.append(nxt)
    return count
