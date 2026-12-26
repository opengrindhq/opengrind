def max_moves(grid: list[list[int]]) -> int:
    # Wrong on purpose: at each column it steps to the biggest value in reach, and never looks at what follows.
    rows, cols = len(grid), len(grid[0])
    best = 0
    for start in range(rows):
        r, steps = start, 0
        for c in range(cols - 1):
            options = [nr for nr in (r - 1, r, r + 1) if 0 <= nr < rows and grid[nr][c + 1] > grid[r][c]]
            if not options:
                break
            r = max(options, key=lambda nr: grid[nr][c + 1])
            steps += 1
        best = max(best, steps)
    return best
