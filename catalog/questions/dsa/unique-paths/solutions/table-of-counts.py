def unique_paths(m: int, n: int) -> int:
    # Every cell in the first row and first column has exactly one route into it.
    ways = [[1] * n for _ in range(m)]
    for r in range(1, m):
        for c in range(1, n):
            ways[r][c] = ways[r - 1][c] + ways[r][c - 1]
    return ways[m - 1][n - 1]
