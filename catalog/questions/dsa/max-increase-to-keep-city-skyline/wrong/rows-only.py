def max_increase_keeping_skyline(grid: list[list[int]]) -> int:
    # Wrong on purpose: each building is capped only by the tallest in its row, and the columns are ignored.
    n = len(grid)
    total = 0
    for r in range(n):
        row_max = max(grid[r])
        for c in range(n):
            total += row_max - grid[r][c]
    return total
