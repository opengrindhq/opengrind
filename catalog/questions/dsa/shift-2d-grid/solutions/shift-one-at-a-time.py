def shift_grid(grid, k):
    m, n = len(grid), len(grid[0])
    for shift in range(1, k + 1):
        last = grid[m - 1][n - 1]
        moved = [[0] * n for _ in range(m)]
        for i in range(m):
            for j in range(n):
                if j > 0:
                    moved[i][j] = grid[i][j - 1]
                elif i > 0:
                    moved[i][j] = grid[i - 1][n - 1]
                else:
                    moved[i][j] = last
        grid = moved
    return grid
