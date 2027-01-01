def find(grid, wanted):
    # Look row by row until the wanted step number turns up.
    for r in range(len(grid)):
        if wanted in grid[r]:
            return r, grid[r].index(wanted)
    return -1, -1


def check_valid_grid(grid):
    n = len(grid)
    if grid[0][0] != 0:
        return False
    row, col = 0, 0  # where the knight stands now
    for step in range(n * n - 1):
        next_step = step + 1
        next_row, next_col = find(grid, next_step)
        row_gap = abs(row - next_row)
        col_gap = abs(col - next_col)
        if min(row_gap, col_gap) != 1 or max(row_gap, col_gap) != 2:
            return False
        row, col = next_row, next_col
    return True
