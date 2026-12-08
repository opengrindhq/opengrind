def best_spread(n, edges, price):
    # Wrong on purpose: node 0 is always the root, so no other root is ever tried.
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    sums = []
    stack = [(0, -1, price[0])]
    while stack:
        u, parent, total = stack.pop()
        sums.append(total)
        for v in adj[u]:
            if v != parent:
                stack.append((v, u, total + price[v]))
    return max(sums) - min(sums)
