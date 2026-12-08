def find_safe_walk(grid: list[list[int]], health: int) -> bool:
    # Wrong on purpose: the walk is only allowed to move right or down.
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
            best[i][j] = min(options) + grid[i][j]
    return best[m - 1][n - 1] < health
