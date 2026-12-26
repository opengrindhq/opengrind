def max_removable_roads(n: int, roads: list[list[int]]) -> int:
    # Wrong on purpose: never checks that each kind of vehicle reaches every city.
    parent = list(range(n + 1))

    def find(city: int) -> int:
        while parent[city] != city:
            city = parent[city]
        return city

    apart = n
    for x, y, z in roads:
        if z == 3:
            a, b = find(x), find(y)
            if a != b:
                parent[a] = b
                apart -= 1
    tree = n - 1
    both = n - apart
    return len(roads) - (tree + tree - both)
