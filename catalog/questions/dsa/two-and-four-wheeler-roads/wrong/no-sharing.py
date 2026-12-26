def max_removable_roads(n: int, roads: list[list[int]]) -> int:
    # Wrong on purpose: counts a full spanning tree for each kind of vehicle, so a type 3 road in both is counted twice.
    def find(p: list[int], city: int) -> int:
        while p[city] != city:
            p[city] = p[p[city]]
            city = p[city]
        return city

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
