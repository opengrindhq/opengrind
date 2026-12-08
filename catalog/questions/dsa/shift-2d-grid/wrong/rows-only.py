def shift_grid(grid, k):
    # Wrong on purpose: rotates each row by itself and never moves a value into the next row.
    n = len(grid[0])
    shift = k % n
    return [row[-shift:] + row[:-shift] if shift else row[:] for row in grid]
