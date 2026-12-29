def largest_magic_square(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    # row_sum[r][c]: total of row r before column c. col_sum[r][c]: total of column c before row r.
    row_sum = [[0] * (n + 1) for _ in range(m)]
    col_sum = [[0] * n for _ in range(m + 1)]
    # down_right[r][c]: total of the diagonal that runs down and right and ends at cell (r - 1, c - 1).
    # down_left[r][c]: total of the diagonal that runs down and left and ends at cell (r - 1, c).
    down_right = [[0] * (n + 1) for _ in range(m + 1)]
    down_left = [[0] * (n + 1) for _ in range(m + 1)]
    for r in range(m):
        below = r + 1
        for c in range(n):
            row_sum[r][c + 1] = row_sum[r][c] + grid[r][c]
            col_sum[below][c] = col_sum[r][c] + grid[r][c]
            down_right[below][c + 1] = down_right[r][c] + grid[r][c]
            down_left[below][c] = down_left[r][c + 1] + grid[r][c]

    for side in range(min(m, n), 1, -1):
        for top in range(m - side + 1):
            for left in range(n - side + 1):
                bottom, right = top + side, left + side
                target = row_sum[top][right] - row_sum[top][left]
                main_total = down_right[bottom][right] - down_right[top][left]
                other_total = down_left[bottom][left] - down_left[top][right]
                ok = main_total == target and other_total == target
                step = 0
                while ok and step < side:
                    r, c = top + step, left + step
                    row_total = row_sum[r][right] - row_sum[r][left]
                    col_total = col_sum[bottom][c] - col_sum[top][c]
                    ok = row_total == target and col_total == target
                    step += 1
                if ok:
                    return side
    return 1
