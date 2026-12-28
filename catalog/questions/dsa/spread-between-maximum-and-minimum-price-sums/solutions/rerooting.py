def best_spread(n, edges, price):
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    # Walk the tree from node 0 with a list, so no recursion is needed. Parents come before children.
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    order = [0]
    for node in order:
        for near in adj[node]:
            if not seen[near]:
                seen[near] = True
                parent[near] = node
                order.append(near)

    # down[v]: the best path that starts at v and stays in its subtree, v's price included.
    # top1[v] and top2[v]: the two best downs among v's children. 0 means there is none.
    down = [0] * n
    top1 = [0] * n
    top1_child = [-1] * n
    top2 = [0] * n
    for v in reversed(order):
        down[v] = price[v] + top1[v]
        p = parent[v]
        if p >= 0:
            if down[v] > top1[p]:
                top2[p] = top1[p]
                top1[p] = down[v]
                top1_child[p] = v
            elif down[v] > top2[p]:
                top2[p] = down[v]

    # up[c]: the best path that starts at c's parent u and never enters c's subtree.
    up = [0] * n
    best = 0
    for u in order:
        for c in adj[u]:
            if c == parent[u]:
                continue
            other = top2[u] if top1_child[u] == c else top1[u]
            longer = max(up[u], other)
            up[c] = price[u] + longer
            best = max(best, down[c], up[c])
    return best
