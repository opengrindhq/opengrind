def count_routes(locations: list[int], start: int, finish: int, fuel: int) -> int:
    n = len(locations)
    mod = 10**9 + 7
    dist = [[abs(locations[i] - locations[j]) for j in range(n)] for i in range(n)]
    # ways[f][c]: routes from city c to finish that burn at most f fuel.
    ways = [[0] * n for _ in range(fuel + 1)]
    for f in range(fuel + 1):
        for c in range(n):
            total = 1 if c == finish else 0  # the route that stops here
            for j, d in enumerate(dist[c]):  # moving to city j burns d
                if j != c and d <= f:
                    total += ways[f - d][j]  # d is at least 1, so this row is final
            ways[f][c] = total % mod
    return ways[fuel][start]
