def regions_by_slashes(grid):
    # Wrong on purpose: counts the pieces inside each cell and never joins neighbouring cells.
    total = 0
    for row in grid:
        for c in row:
            total += 1 if c == " " else 2
    return total
