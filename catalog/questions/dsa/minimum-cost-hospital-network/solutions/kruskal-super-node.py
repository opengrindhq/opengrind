def min_hospital_cost(cities: int, roads: list[list[int]], hospital_cost: int) -> int:
    # City `cities` is an extra node: a hospital is a link from a city to it.
    hub = cities
    parent = list(range(cities + 1))

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    edges = [(cost, a, b) for a, b, cost in roads]
    edges += [(hospital_cost, c, hub) for c in range(cities)]
    edges.sort()
    total = 0
    for cost, a, b in edges:
        root_a, root_b = find(a), find(b)
        if root_a != root_b:
            parent[root_a] = root_b
            total += cost
    return total
