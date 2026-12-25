def min_cost_to_supply_water(wells, pipes):
    n = len(wells)
    # Node 0 is an imaginary source. A well at a house is a line from the source to it.
    options = [[0, house, cost] for house, cost in enumerate(wells, 1)] + pipes
    group = list(range(n + 1))
    total = 0
    for _ in range(n):
        best = None
        for option in options:
            a, b, cost = option
            if group[a] != group[b] and (best is None or cost < best[2]):
                best = option
        a, b, cost = best
        old_label, new_label = group[b], group[a]
        for node in range(n + 1):
            if group[node] == old_label:
                group[node] = new_label
        total += cost
    return total
