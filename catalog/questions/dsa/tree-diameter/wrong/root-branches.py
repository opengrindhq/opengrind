def tree_diameter(n, edges):
    # Wrong on purpose: assumes the longest path passes through node 0, and adds its two deepest branches.
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    order = [0]
    for node in order:
        for nxt in adj[node]:
            if not seen[nxt]:
                seen[nxt] = True
                parent[nxt] = node
                order.append(nxt)
    down = [0] * n  # the longest way down from each node
    for node in reversed(order):
        if parent[node] >= 0:
            down[parent[node]] = max(down[parent[node]], down[node] + 1)
    branches = sorted((down[c] + 1 for c in adj[0]), reverse=True) + [0, 0]
    return branches[0] + branches[1]
