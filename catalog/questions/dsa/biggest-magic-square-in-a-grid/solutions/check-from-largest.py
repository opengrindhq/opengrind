def largest_magic_square(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    # row_sum[i][j]: total of row i before column j. col_sum[i][j]: total of column j before row i.
    row_sum = [[0] * (n + 1) for _ in range(m)]
    for i in range(m):
        for j in range(n):
            row_sum[i][j + 1] = row_sum[i][j] + grid[i][j]
    col_sum = [[0] * n for _ in range(m + 1)]
    for i in range(m):
        for j in range(n):
            col_sum[i + 1][j] = col_sum[i][j] + grid[i][j]
    # down_right[i][j] and down_left[i][j] total the diagonals that end just above and left of (i, j).
    down_right = [[0] * (n + 1) for _ in range(m + 1)]
    down_left = [[0] * (n + 1) for _ in range(m + 1)]
    for i in range(m):
        for j in range(n):
            down_right[i + 1][j + 1] = down_right[i][j] + grid[i][j]
    for i in range(m):
        for j in range(n - 1, -1, -1):
            down_left[i + 1][j] = down_left[i][j + 1] + grid[i][j]

    for k in range(min(m, n), 1, -1):
        for i in range(m - k + 1):
            for j in range(n - k + 1):
                target = row_sum[i][j + k] - row_sum[i][j]
                ok = all(row_sum[i + t][j + k] - row_sum[i + t][j] == target for t in range(k))
                ok = ok and all(col_sum[i + k][j + t] - col_sum[i][j + t] == target for t in range(k))
                ok = ok and down_right[i + k][j + k] - down_right[i][j] == target
                ok = ok and down_left[i + k][j] - down_left[i][j + k] == target
                if ok:
                    return k
    return 1
