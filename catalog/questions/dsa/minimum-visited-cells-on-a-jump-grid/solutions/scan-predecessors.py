def minimum_visited_cells(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    INF = float("inf")
    cells = [[INF] * n for _ in range(m)]
    cells[0][0] = 1
    for i in range(m):
        for j in range(n):
            if i == 0 and j == 0:
                continue
            # Only cells in the same row to the left or the same column above can jump here.
            best = INF
            for k in range(j):
                if k + grid[i][k] >= j:
                    best = min(best, cells[i][k] + 1)
            for k in range(i):
                if k + grid[k][j] >= i:
                    best = min(best, cells[k][j] + 1)
            cells[i][j] = best
    return cells[m - 1][n - 1] if cells[m - 1][n - 1] != INF else -1
