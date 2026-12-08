def breadth_first_order(adj):
    seen = [False] * len(adj)
    line = [0]
    order = []
    i = 0
    while i < len(line):
        u = line[i]
        i += 1
        seen[u] = True
        order.append(u)
        for v in adj[u]:
            if not seen[v]:
                line.append(v)
    return order
