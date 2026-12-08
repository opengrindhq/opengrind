def can_reach_with_key(grid: list[list[int]]) -> bool:
    # Wrong on purpose: the top-left cell is never charged for its door.
    n = len(grid)
    INF = 2
    best = [[INF] * n for _ in range(n)]
    for i in range(n):
        for j in range(n):
            if i == 0 and j == 0:
                best[0][0] = 0
                continue
            prev = INF
            if i > 0:
                prev = min(prev, best[i - 1][j])
            if j > 0:
                prev = min(prev, best[i][j - 1])
            best[i][j] = min(INF, prev + grid[i][j])
    return best[n - 1][n - 1] <= 1
