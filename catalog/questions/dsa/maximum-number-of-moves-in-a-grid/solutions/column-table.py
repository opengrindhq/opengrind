def max_moves(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    # best[r] is the most steps you can make from row r in the column being filled.
    best = [0] * rows
    for c in range(cols - 2, -1, -1):
        new = [0] * rows
        for r in range(rows):
            for nr in (r - 1, r, r + 1):
                if 0 <= nr < rows and grid[nr][c + 1] > grid[r][c]:
                    new[r] = max(new[r], best[nr] + 1)
        best = new
    return max(best)
