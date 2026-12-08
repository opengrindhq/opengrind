def breadth_first_order(adj):
    seen = [False] * len(adj)
    seen[0] = True
    order = [0]
    i = 0
    while i < len(order):
        u = order[i]
        i += 1
        for v in adj[u]:
            if not seen[v]:
                seen[v] = True
                order.append(v)
    return order
