def max_moves(grid: list[list[int]]) -> int:
    # Wrong on purpose: steps one row up are never taken.
    rows, cols = len(grid), len(grid[0])
    best = [0] * rows
    for c in range(cols - 2, -1, -1):
        new = [0] * rows
        for r in range(rows):
            for nr in (r, r + 1):
                if nr < rows and grid[nr][c + 1] > grid[r][c]:
                    new[r] = max(new[r], best[nr] + 1)
        best = new
    return max(best)
