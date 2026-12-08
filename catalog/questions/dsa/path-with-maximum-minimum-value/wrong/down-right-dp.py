def maximum_minimum_path(grid: list[list[int]]) -> int:
    # Wrong on purpose: a route may only step right or down, so it never turns back up or left.
    m, n = len(grid), len(grid[0])
    best = [[0] * n for _ in range(m)]
    for i in range(m):
        for j in range(n):
            if i == 0 and j == 0:
                best[i][j] = grid[0][0]
                continue
            options = []
            if i > 0:
                options.append(best[i - 1][j])
            if j > 0:
                options.append(best[i][j - 1])
            best[i][j] = min(grid[i][j], max(options))
    return best[m - 1][n - 1]
