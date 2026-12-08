def min_cost_to_supply_water(wells, pipes):
    n = len(wells)
    # Node 0 is the imaginary source: an edge from it to a house is that house's well.
    options = [(cost, 0, i + 1) for i, cost in enumerate(wells)]
    options += [(cost, a, b) for a, b, cost in pipes]
    options.sort()

    parent = list(range(n + 1))

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    total = 0
    for cost, a, b in options:
        ra, rb = find(a), find(b)
        if ra != rb:
            parent[ra] = rb
            total += cost
    return total
