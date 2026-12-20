def unique_paths(m: int, n: int) -> int:
    # Every cell of the first row and the first column has one route into it: straight along the edge.
    ways = [[1] * n for _ in range(m)]
    for r in range(1, m):
        for c in range(1, n):
            above = ways[r - 1][c]  # routes whose last move is down
            left = ways[r][c - 1]  # routes whose last move is right
            ways[r][c] = above + left
    return ways[m - 1][n - 1]
