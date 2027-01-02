def greatest_score_gain(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    INF = float("inf")
    # lowest[i][j]: the smallest value in the rectangle from the top-left corner down to cell (i, j).
    lowest = [[INF] * n for _ in range(m)]
    best = -INF
    for i in range(m):
        for j in range(n):
            # The rectangles above and to the left together cover every cell a move here can start from.
            above = lowest[i - 1][j] if i > 0 else INF
            left = lowest[i][j - 1] if j > 0 else INF
            before = min(above, left)
            if before < INF:
                gain = grid[i][j] - before
                best = max(best, gain)
            lowest[i][j] = min(grid[i][j], before)
    return best
