def max_moves(grid: list[list[int]]) -> int:
    # Wrong on purpose: steps one row up are never taken.
    rows, cols = len(grid), len(grid[0])
    best = [0] * rows
    for c in range(cols - 2, -1, -1):
        after = best
        best = [0] * rows
        for r in range(rows):
            for nr in (r, r + 1):
                if nr < rows and grid[nr][c + 1] > grid[r][c]:
                    best[r] = max(best[r], after[nr] + 1)
    return max(best)
