def min_operations(grid: list[list[int]]) -> int:
    # Wrong on purpose: keep each 1 that touches no kept 1 above or to its left, remove the rest.
    kept = set()
    removed = 0
    for r in range(len(grid)):
        for c in range(len(grid[0])):
            if grid[r][c] != 1:
                continue
            if (r - 1, c) in kept or (r, c - 1) in kept:
                removed += 1
            else:
                kept.add((r, c))
    return removed
