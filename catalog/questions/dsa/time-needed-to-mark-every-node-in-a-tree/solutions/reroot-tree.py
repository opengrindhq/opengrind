def time_taken(edges: list[list[int]]) -> list[int]:
    n = len(edges) + 1
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    # Stepping into a node costs one step if its number is odd and two if it is even.
    cost = [1 if v % 2 else 2 for v in range(n)]

    # Root at node 0 and list the nodes so that every parent comes before its children.
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    order = []
    todo = [0]
    while todo:
        v = todo.pop()
        order.append(v)
        for w in adj[v]:
            if not seen[w]:
                seen[w] = True
                parent[w] = v
                todo.append(w)

    # down[v]: the slowest mark reached inside v's subtree, counted from v.
    down = [0] * n
    for v in reversed(order):
        if parent[v] >= 0:
            p = parent[v]
            down[p] = max(down[p], cost[v] + down[v])

    # up[v]: the slowest mark reached outside v's subtree, counted from v.
    up = [0] * n
    for v in order:
        best = second = 0
        best_child = -1
        for c in adj[v]:
            if c == parent[v]:
                continue
            val = cost[c] + down[c]
            if val > best:
                second, best, best_child = best, val, c
            elif val > second:
                second = val
        for c in adj[v]:
            if c == parent[v]:
                continue
            other = second if c == best_child else best
            up[c] = cost[v] + max(up[v], other)

    return [max(down[v], up[v]) for v in range(n)]
