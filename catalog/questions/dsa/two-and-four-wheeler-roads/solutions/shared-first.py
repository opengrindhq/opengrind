def max_removable_roads(n: int, roads: list[list[int]]) -> int:
    def find(parent: list[int], city: int) -> int:
        while parent[city] != city:
            parent[city] = parent[parent[city]]
            city = parent[city]
        return city

    def join(parent: list[int], a: int, b: int) -> None:
        parent[find(parent, a)] = find(parent, b)

    def groups(parent: list[int]) -> int:
        return sum(1 for i in range(1, n + 1) if find(parent, i) == i)

    shared = list(range(n + 1))
    two = list(range(n + 1))
    four = list(range(n + 1))
    for x, y, z in roads:
        if z == 3:
            join(shared, x, y)
        if z != 2:
            join(two, x, y)
        if z != 1:
            join(four, x, y)
    if groups(two) > 1 or groups(four) > 1:
        return -1
    tree = n - 1  # roads that link all n cities for one kind of vehicle
    apart = groups(shared)  # groups the type 3 roads leave
    both = n - apart  # type 3 roads that serve both kinds
    kept = tree + tree - both
    return len(roads) - kept
