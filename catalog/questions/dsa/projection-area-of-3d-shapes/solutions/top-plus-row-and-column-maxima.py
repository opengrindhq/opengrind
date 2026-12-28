def projection_area(grid: list[list[int]]) -> int:
    n = len(grid)
    top = front = side = 0
    for i in range(n):
        # One pass reads row i and column i. Each casts one strip, as high as its tallest tower.
        row_max = col_max = 0
        for j in range(n):
            if grid[i][j] > 0:
                top += 1
            row_max = max(row_max, grid[i][j])
            col_max = max(col_max, grid[j][i])
        front += row_max
        side += col_max
    return top + front + side
