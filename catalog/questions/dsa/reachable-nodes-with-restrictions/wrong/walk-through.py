def reachable_nodes(n, edges, restricted):
    # Wrong on purpose: blocked nodes are left out of the count, but the search still walks through them.
    blocked = set(restricted)
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    seen = [False] * n
    seen[0] = True
    stack = [0]
    count = 0
    while stack:
        node = stack.pop()
        if node not in blocked:
            count += 1
        for nxt in adj[node]:
            if not seen[nxt]:
                seen[nxt] = True
                stack.append(nxt)
    return count
