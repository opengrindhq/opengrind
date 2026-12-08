def min_path_sum(grid: list[list[int]]) -> int:
    # Wrong on purpose: from each cell, step to whichever neighbour is cheaper right now.
    rows, cols = len(grid), len(grid[0])
    r, c = 0, 0
    total = grid[0][0]
    while (r, c) != (rows - 1, cols - 1):
        options = []
        if c + 1 < cols:
            options.append((grid[r][c + 1], r, c + 1))
        if r + 1 < rows:
            options.append((grid[r + 1][c], r + 1, c))
        _, r, c = min(options)
        total += grid[r][c]
    return total
