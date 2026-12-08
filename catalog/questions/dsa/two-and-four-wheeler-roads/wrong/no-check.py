def max_removable_roads(n: int, roads: list[list[int]]) -> int:
    # Wrong on purpose: never checks that each vehicle type reaches every city.
    parent = list(range(n + 1))

    def find(x: int) -> int:
        while parent[x] != x:
            x = parent[x]
        return x

    groups = n
    for x, y, z in roads:
        if z == 3:
            a, b = find(x), find(y)
            if a != b:
                parent[a] = b
                groups -= 1
    return len(roads) - (n - 2 + groups)
