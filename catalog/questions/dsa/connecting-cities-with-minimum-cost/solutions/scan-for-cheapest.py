def minimum_cost(n, edges):
    group = list(range(n + 1))
    total = 0
    joined = 0
    while joined < n - 1:
        best = None
        for road in edges:
            u, v, cost = road
            if group[u] != group[v] and (best is None or cost < best[2]):
                best = road
        if best is None:
            return -1
        u, v, cost = best
        old_label, new_label = group[v], group[u]
        for city in range(1, n + 1):
            if group[city] == old_label:
                group[city] = new_label
        total += cost
        joined += 1
    return total
