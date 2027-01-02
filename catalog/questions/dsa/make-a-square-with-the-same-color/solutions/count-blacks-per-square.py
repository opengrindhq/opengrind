def can_make_square(grid):
    for top in range(2):
        for left in range(2):
            cells = [grid[top][left], grid[top][left + 1], grid[top + 1][left], grid[top + 1][left + 1]]
            blacks = cells.count("B")
            # Two of each color needs two changes. Any other count needs one or none.
            if blacks != 2:
                return True
    return False
