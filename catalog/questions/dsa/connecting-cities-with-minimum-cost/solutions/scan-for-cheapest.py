def minimum_cost(n, edges):
    group = list(range(n + 1))
    total = 0
    joins = 0
    while joins < n - 1:
        best = None
        for u, v, cost in edges:
            if group[u] != group[v] and (best is None or cost < best[2]):
                best = (u, v, cost)
        if best is None:
            return -1
        u, v, cost = best
        old, new = group[v], group[u]
        for city in range(1, n + 1):
            if group[city] == old:
                group[city] = new
        total += cost
        joins += 1
    return total
