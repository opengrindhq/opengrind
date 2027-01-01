def check_valid_grid(grid):
    # Wrong on purpose: gaps of 3 and 0 also add up to 3, so a straight jump of three passes.
    n = len(grid)
    square = [None] * (n * n)
    for row in range(n):
        for col in range(n):
            square[grid[row][col]] = (row, col)
    if square[0] != (0, 0):
        return False
    for step in range(n * n - 1):
        (r1, c1), (r2, c2) = square[step], square[step + 1]
        if abs(r1 - r2) + abs(c1 - c2) != 3:
            return False
    return True
