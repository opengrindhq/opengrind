def time_taken(edges: list[list[int]]) -> list[int]:
    n = len(edges) + 1
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    # Stepping into a node costs one step if its number is odd and two if it is even.
    cost = [1 if v % 2 else 2 for v in range(n)]

    # Root at node 0 and list the nodes so that every parent comes before its children.
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    order = []
    todo = [0]
    while todo:
        x = todo.pop()
        order.append(x)
        for y in adj[x]:
            if not seen[y]:
                seen[y] = True
                parent[y] = x
                todo.append(y)

    # down[v]: the slowest mark reached inside v's subtree, counted from v.
    down = [0] * n
    for v in reversed(order):
        if parent[v] >= 0:
            p = parent[v]
            through = cost[v] + down[v]
            down[p] = max(down[p], through)

    # up[v]: the slowest mark reached outside v's subtree, counted from v.
    up = [0] * n
    for u in order:
        best = second = 0
        best_child = -1
        for c in adj[u]:
            if c == parent[u]:
                continue
            through = cost[c] + down[c]
            if through > best:
                second, best, best_child = best, through, c
            elif through > second:
                second = through
        for c in adj[u]:
            if c == parent[u]:
                continue
            # A path never turns back, so c's own side is left out.
            other = second if c == best_child else best
            longer = max(up[u], other)
            up[c] = cost[u] + longer

    times = [0] * n
    for v in range(n):
        times[v] = max(down[v], up[v])
    return times
