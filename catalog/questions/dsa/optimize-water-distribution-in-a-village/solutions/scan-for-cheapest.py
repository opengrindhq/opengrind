def min_cost_to_supply_water(wells, pipes):
    n = len(wells)
    # Node 0 is the imaginary source: an edge from it to a house is that house's well.
    options = [(cost, 0, i + 1) for i, cost in enumerate(wells)]
    options += [(cost, a, b) for a, b, cost in pipes]
    group = list(range(n + 1))
    total = 0
    for _ in range(n):
        best = None
        for option in options:
            if group[option[1]] != group[option[2]] and (best is None or option[0] < best[0]):
                best = option
        cost, a, b = best
        old, new = group[b], group[a]
        for node in range(n + 1):
            if group[node] == old:
                group[node] = new
        total += cost
    return total
