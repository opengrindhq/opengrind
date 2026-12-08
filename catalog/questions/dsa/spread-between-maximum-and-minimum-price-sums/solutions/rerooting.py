def best_spread(n, edges, price):
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    parent = [-1] * n
    order = [0]
    seen = [False] * n
    seen[0] = True
    for u in order:
        for v in adj[u]:
            if not seen[v]:
                seen[v] = True
                parent[v] = u
                order.append(v)

    # down[u]: the best path from u that goes into its subtree, u's price included.
    down = [0] * n
    top1 = [0] * n
    top1_child = [-1] * n
    top2 = [0] * n
    for u in reversed(order):
        down[u] = price[u] + top1[u]
        p = parent[u]
        if p >= 0:
            if down[u] > top1[p]:
                top2[p] = top1[p]
                top1[p] = down[u]
                top1_child[p] = u
            elif down[u] > top2[p]:
                top2[p] = down[u]

    # up[c]: the best path that starts at c's parent and never enters c's subtree.
    up = [0] * n
    best = 0
    for u in order:
        for c in adj[u]:
            if c == parent[u]:
                continue
            other = top2[u] if top1_child[u] == c else top1[u]
            up[c] = price[u] + max(up[u], other)
            best = max(best, down[c], up[c])
    return best
