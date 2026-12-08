def count_routes(locations: list[int], start: int, finish: int, fuel: int) -> int:
    n = len(locations)
    mod = 10**9 + 7
    dist = [[abs(locations[i] - locations[j]) for j in range(n)] for i in range(n)]
    # ways[f][c]: valid routes from city c to finish that cost at most f fuel.
    ways = [[0] * n for _ in range(fuel + 1)]
    for f in range(fuel + 1):
        row = ways[f]
        for c in range(n):
            total = 1 if c == finish else 0
            for j in range(n):
                d = dist[c][j]
                if j != c and d <= f:
                    total += ways[f - d][j]
            row[c] = total % mod
    return ways[fuel][start]
