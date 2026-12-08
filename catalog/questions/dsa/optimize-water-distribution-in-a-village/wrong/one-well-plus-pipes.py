# Wrong on purpose: joins the houses with the cheapest pipes only, then adds one well at the cheapest house.
def min_cost_to_supply_water(wells, pipes):
    parent = list(range(len(wells) + 1))

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    total = 0
    for a, b, cost in sorted(pipes, key=lambda pipe: pipe[2]):
        ra, rb = find(a), find(b)
        if ra != rb:
            parent[ra] = rb
            total += cost
    return total + min(wells)
