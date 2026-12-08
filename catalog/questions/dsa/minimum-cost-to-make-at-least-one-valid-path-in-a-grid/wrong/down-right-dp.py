def min_cost(grid: list[list[int]]) -> int:
    m = len(grid)
    n = len(grid[0])
    dp = [[float("inf")] * n for _ in range(m)]
    dp[0][0] = 0

    for r in range(m):
        for c in range(n):
            if r == 0 and c == 0:
                continue
            from_top = float("inf")
            if r > 0:
                cost = 0 if grid[r - 1][c] == 3 else 1
                from_top = dp[r - 1][c] + cost
            from_left = float("inf")
            if c > 0:
                cost = 0 if grid[r][c - 1] == 1 else 1
                from_left = dp[r][c - 1] + cost
            dp[r][c] = min(from_top, from_left)

    return int(dp[m - 1][n - 1])
