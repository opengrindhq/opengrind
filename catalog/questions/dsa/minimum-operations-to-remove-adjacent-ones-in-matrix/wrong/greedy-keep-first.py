def min_operations(grid: list[list[int]]) -> int:
    # Wrong on purpose: keep each 1 that touches no kept 1 above or to its left, remove the rest.
    cols = len(grid[0])
    ones = [r * cols + c for r in range(len(grid)) for c in range(cols) if grid[r][c] == 1]
    kept = set()
    removed = 0
    for cell in ones:
        r, c = divmod(cell, cols)
        if (r - 1, c) in kept or (r, c - 1) in kept:
            removed += 1
        else:
            kept.add((r, c))
    return removed
