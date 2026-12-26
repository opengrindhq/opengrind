def max_moves(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    best = 0
    for start in range(rows):
        stack = [(start, 0, 0)]  # (row, column, steps so far)
        while stack:
            r, c, steps = stack.pop()
            here = grid[r][c]
            best = max(best, steps)
            if c + 1 == cols:
                continue
            for nr in (r - 1, r, r + 1):
                if 0 <= nr < rows and grid[nr][c + 1] > here:
                    stack.append((nr, c + 1, steps + 1))
    return best
