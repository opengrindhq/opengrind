def min_cost_to_supply_water(wells, pipes):
    n = len(wells)
    # Node 0 is an imaginary source. A well at a house is a line from the source to it.
    options = [[0, house, cost] for house, cost in enumerate(wells, 1)] + pipes
    options.sort(key=lambda option: option[2])

    parent = list(range(n + 1))

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    total = 0
    for a, b, cost in options:
        root_a, root_b = find(a), find(b)
        if root_a != root_b:
            parent[root_a] = root_b
            total += cost
    return total
