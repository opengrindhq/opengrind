def check_valid_grid(grid):
    n = len(grid)
    square = [None] * (n * n)  # square[step] is the (row, col) where that step happened
    for row in range(n):
        for col in range(n):
            square[grid[row][col]] = (row, col)
    if square[0] != (0, 0):
        return False
    for step in range(n * n - 1):
        (r1, c1), (r2, c2) = square[step], square[step + 1]
        if sorted((abs(r1 - r2), abs(c1 - c2))) != [1, 2]:
            return False
    return True
