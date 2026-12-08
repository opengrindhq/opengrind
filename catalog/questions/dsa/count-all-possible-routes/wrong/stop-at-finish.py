def count_routes(locations: list[int], start: int, finish: int, fuel: int) -> int:
    # Wrong on purpose: a route stops the first time it reaches finish.
    n = len(locations)
    mod = 10**9 + 7
    ways = [[0] * n for _ in range(fuel + 1)]
    for f in range(fuel + 1):
        for c in range(n):
            if c == finish:
                ways[f][c] = 1
                continue
            total = 0
            for j in range(n):
                cost = abs(locations[c] - locations[j])
                if j != c and cost <= f:
                    total += ways[f - cost][j]
            ways[f][c] = total % mod
    return ways[fuel][start]
