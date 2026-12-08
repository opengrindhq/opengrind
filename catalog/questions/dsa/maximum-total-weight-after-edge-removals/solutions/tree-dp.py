def maximize_sum_of_weights(edges: list[list[int]], k: int) -> int:
    n = len(edges) + 1
    adj = [[] for _ in range(n)]
    for u, v, w in edges:
        adj[u].append((v, w))
        adj[v].append((u, w))
    # Walk the tree from node 0 without recursion, so a long path cannot overflow the stack.
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    order = []
    stack = [0]
    while stack:
        v = stack.pop()
        order.append(v)
        for u, _ in adj[v]:
            if not seen[u]:
                seen[u] = True
                parent[u] = v
                stack.append(u)
    # free[v]: best total in v's part of the tree when the edge to its parent is removed.
    # kept[v]: the same, when the edge to its parent is kept, so v may keep one fewer child edge.
    free = [0] * n
    kept = [0] * n
    for v in reversed(order):
        base = 0
        gains = []
        for u, w in adj[v]:
            if u == parent[v]:
                continue
            base += free[u]
            gains.append(kept[u] + w - free[u])
        gains.sort(reverse=True)
        free[v] = base + sum(g for g in gains[:k] if g > 0)
        kept[v] = base + sum(g for g in gains[:k - 1] if g > 0)
    return free[0]
