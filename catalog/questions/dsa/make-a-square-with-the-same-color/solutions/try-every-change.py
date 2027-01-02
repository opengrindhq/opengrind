def can_make_square(grid):
    # These nine changes cover making no change too: a square that is already one color
    # survives a change to any cell outside it.
    for cell in range(9):
        row, col = divmod(cell, 3)
        before = grid[row][col]
        after = "W" if before == "B" else "B"
        changed = [line[:] for line in grid]
        changed[row][col] = after
        for top in range(2):
            for left in range(2):
                color = changed[top][left]
                same = (changed[top][left + 1] == color
                        and changed[top + 1][left] == color
                        and changed[top + 1][left + 1] == color)
                if same:
                    return True
    return False
