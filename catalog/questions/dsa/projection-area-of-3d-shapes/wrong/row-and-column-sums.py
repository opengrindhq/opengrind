def projection_area(grid: list[list[int]]) -> int:
    # Wrong on purpose: the front and side shadows add up every tower in a row or column.
    n = len(grid)
    top = front = side = 0
    for i in range(n):
        row_sum = col_sum = 0
        for j in range(n):
            if grid[i][j] > 0:
                top += 1
            row_sum += grid[i][j]
            col_sum += grid[j][i]
        front += row_sum
        side += col_sum
    return top + front + side
