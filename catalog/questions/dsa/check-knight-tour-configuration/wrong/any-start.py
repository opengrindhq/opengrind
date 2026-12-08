def check_valid_grid(grid):
    # Wrong on purpose: checks every jump but never checks where step 0 is.
    n = len(grid)
    square = [None] * (n * n)
    for row in range(n):
        for col in range(n):
            square[grid[row][col]] = (row, col)
    for step in range(n * n - 1):
        (r1, c1), (r2, c2) = square[step], square[step + 1]
        if sorted((abs(r1 - r2), abs(c1 - c2))) != [1, 2]:
            return False
    return True
