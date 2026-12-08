def min_path_sum(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    # best[c] holds the cheapest total to the cell in the current row and column c.
    best = [0] * cols
    for r in range(rows):
        for c in range(cols):
            if r == 0 and c == 0:
                best[c] = grid[0][0]
            elif r == 0:
                best[c] = best[c - 1] + grid[r][c]
            elif c == 0:
                best[c] = best[c] + grid[r][c]
            else:
                best[c] = min(best[c], best[c - 1]) + grid[r][c]
    return best[cols - 1]
