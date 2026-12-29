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
        node = stack.pop()
        order.append(node)
        for u, _ in adj[node]:
            if not seen[u]:
                seen[u] = True
                parent[u] = node
                stack.append(u)
    # removed[v]: best total in v's part of the tree when the edge to its parent is removed.
    # kept[v]: the same, when the edge to its parent is kept, so v has one slot fewer for its child edges.
    removed = [0] * n
    kept = [0] * n
    for v in reversed(order):
        base = 0
        gains = []
        for u, w in adj[v]:
            if u == parent[v]:
                continue
            with_edge = kept[u] + w
            without_edge = removed[u]
            base += without_edge
            gain = with_edge - without_edge
            gains.append(gain)
        gains.sort(reverse=True)
        all_slots = base + sum(g for g in gains[:k] if g > 0)
        one_fewer = base + sum(g for g in gains[:k - 1] if g > 0)
        removed[v] = all_slots
        kept[v] = one_fewer
    return removed[0]
