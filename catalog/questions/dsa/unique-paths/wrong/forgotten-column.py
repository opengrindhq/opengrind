def unique_paths(m: int, n: int) -> int:
    # Wrong on purpose: the first column is left at zero instead of one route per cell.
    ways = [[0] * n for _ in range(m)]
    for c in range(n):
        ways[0][c] = 1
    for r in range(1, m):
        for c in range(1, n):
            ways[r][c] = ways[r - 1][c] + ways[r][c - 1]
    return ways[m - 1][n - 1]
