def breadth_first_order(adj):
    order = [0]
    i = 0
    while i < len(order):
        u = order[i]
        i += 1
        for v in adj[u]:
            if v not in order:
                order.append(v)
    return order
