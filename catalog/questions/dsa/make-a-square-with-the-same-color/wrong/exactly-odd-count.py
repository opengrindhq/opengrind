def can_make_square(grid):
    for top in range(2):
        for left in range(2):
            cells = [grid[top][left], grid[top][left + 1], grid[top + 1][left], grid[top + 1][left + 1]]
            if cells.count('B') in (1, 3):
                return True
    return False
