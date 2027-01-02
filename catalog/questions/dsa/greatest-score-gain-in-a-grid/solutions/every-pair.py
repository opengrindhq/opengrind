def greatest_score_gain(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    INF = float("inf")
    best = -INF
    for i in range(m):
        for j in range(n):
            # before: the lowest value among all the cells a move to (i, j) can start from.
            before = INF
            for a in range(i + 1):
                for b in range(j + 1):
                    if a < i or b < j:
                        before = min(before, grid[a][b])
            if before < INF:
                gain = grid[i][j] - before
                best = max(best, gain)
    return best
