def minimum_operations(grid: list[list[int]]) -> int:
    # Wrong on purpose: each cell is compared with the value above as it was given, not as it was raised.
    total = 0
    for col in range(len(grid[0])):
        for r in range(1, len(grid)):
            above = grid[r - 1][col]
            if grid[r][col] <= above:
                total += above + 1 - grid[r][col]
    return total
