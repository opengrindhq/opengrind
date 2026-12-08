def breadth_first_order(adj):
    seen = [False] * len(adj)
    seen[0] = True
    stack = [0]
    order = []
    while stack:
        u = stack.pop()
        order.append(u)
        for v in adj[u]:
            if not seen[v]:
                seen[v] = True
                stack.append(v)
    return order
