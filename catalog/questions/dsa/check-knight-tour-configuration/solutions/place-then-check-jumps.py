def check_valid_grid(grid):
    n = len(grid)
    square = [None] * (n * n)  # square[step] is the (row, col) where that step happened
    for row in range(n):
        for col in range(n):
            square[grid[row][col]] = (row, col)
    start = square[0]
    if start != (0, 0):
        return False
    for step in range(n * n - 1):
        next_step = step + 1
        row_gap = abs(square[step][0] - square[next_step][0])
        col_gap = abs(square[step][1] - square[next_step][1])
        if min(row_gap, col_gap) != 1 or max(row_gap, col_gap) != 2:
            return False
    return True
