def min_flips(grid):
    m, n = len(grid), len(grid[0])
    total = 0
    for i in range((m + 1) // 2):
        rows = {i, m - 1 - i}
        for j in range((n + 1) // 2):
            cols = {j, n - 1 - j}
            cells = [grid[r][c] for r in rows for c in cols]
            ones = sum(cells)
            # Wrong: each group takes its cheaper value, and the total of 1s is never checked.
            total += min(ones, len(cells) - ones)
    return total
