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
            sources = [(i, k) for k in range(j) if k + grid[i][k] >= j]
            sources += [(k, j) for k in range(i) if k + grid[k][j] >= i]
            before = min((cells[r][c] for r, c in sources), default=INF)
            cells[i][j] = before + 1
    return cells[m - 1][n - 1] if cells[m - 1][n - 1] != INF else -1
