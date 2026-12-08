def max_removable_roads(n: int, roads: list[list[int]]) -> int:
    # Wrong on purpose: gives each vehicle type its own spanning tree and never shares a type 3 road.
    def find(p: list[int], x: int) -> int:
        while p[x] != x:
            p[x] = p[p[x]]
            x = p[x]
        return x

    two = list(range(n + 1))
    four = list(range(n + 1))
    for x, y, z in roads:
        if z != 2:
            two[find(two, x)] = find(two, y)
        if z != 1:
            four[find(four, x)] = find(four, y)
    for p in (two, four):
        if sum(1 for i in range(1, n + 1) if find(p, i) == i) > 1:
            return -1
    return len(roads) - 2 * (n - 1)
