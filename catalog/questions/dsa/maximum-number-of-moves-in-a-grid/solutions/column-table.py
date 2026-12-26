def max_moves(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    # A cell's count is the most steps you can make from it. best holds one column of counts.
    best = [0] * rows  # no step leaves the last column
    for c in range(cols - 2, -1, -1):
        after = best  # the counts of the column to the right
        best = [0] * rows
        for r in range(rows):
            here = grid[r][c]
            up, down, right = r - 1, r + 1, c + 1
            for nr in (up, r, down):
                if 0 <= nr < rows and grid[nr][right] > here:
                    best[r] = max(best[r], after[nr] + 1)
    return max(best)
