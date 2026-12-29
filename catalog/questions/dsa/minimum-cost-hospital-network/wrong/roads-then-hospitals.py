def min_hospital_cost(cities: int, roads: list[list[int]], hospital_cost: int) -> int:
    # Wrong on purpose: build the cheapest roads first, then one hospital per group they leave.
    parent = list(range(cities))

    def find(x: int) -> int:
        while parent[x] != x:
            x = parent[x]
        return x

    total = 0
    for a, b, cost in sorted(roads, key=lambda r: r[2]):
        root_a, root_b = find(a), find(b)
        if root_a != root_b:
            parent[root_a] = root_b
            total += cost
    groups = len({find(c) for c in range(cities)})
    return total + groups * hospital_cost
