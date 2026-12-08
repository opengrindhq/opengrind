# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.


def random_small(rng):
    rows = rng.int(2, 6)
    cols = rng.int(2, 6)
    grid = [['#' if rng.int(0, 2) == 0 else '.' for _ in range(cols)] for _ in range(rows)]
    start_row = rng.int(0, rows - 1)
    start_col = rng.int(0, cols - 1)
    end_row = rng.int(0, rows - 1)
    end_col = rng.int(0, cols - 1)
    grid[start_row][start_col] = '.'
    grid[end_row][end_col] = '.'
    return {'grid': grid, 'start_row': start_row, 'start_col': start_col, 'end_row': end_row, 'end_col': end_col}


def random_grid(rng):
    # Sixty by sixty, about 30 percent blocked, start bottom-left and end top-right.
    n = 60
    grid = [['#' if rng.int(0, 9) < 3 else '.' for _ in range(n)] for _ in range(n)]
    grid[n - 1][0] = '.'
    grid[0][n - 1] = '.'
    return {'grid': grid, 'start_row': n - 1, 'start_col': 0, 'end_row': 0, 'end_col': n - 1}


def tall_column(rng):
    # Only the top and bottom rows are free, so the only way up is one jump of 59 cells.
    n = 60
    grid = [['.' if r == 0 or r == n - 1 else '#' for _ in range(n)] for r in range(n)]
    start_col = rng.int(0, n - 1)
    end_col = rng.int(0, n - 1)
    return {'grid': grid, 'start_row': n - 1, 'start_col': start_col, 'end_row': 0, 'end_col': end_col}


def checker_wall(rng):
    # Every fourth row is a wall with one free gap; the gap column is random.
    n = 60
    gap = rng.int(0, n - 1)
    grid = []
    for r in range(n):
        if r % 4 == 2:
            row = ['#'] * n
            row[gap] = '.'
        else:
            row = ['.'] * n
        grid.append(row)
    return {'grid': grid, 'start_row': n - 1, 'start_col': 0, 'end_row': 0, 'end_col': n - 1}
