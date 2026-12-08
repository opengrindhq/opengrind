def equal_pairs(grid: list[list[int]]) -> int:
    # Wrong on purpose: a row and a column count as equal when their first and last numbers match.
    n = len(grid)
    count = 0
    for r in range(n):
        for c in range(n):
            if grid[r][0] == grid[0][c] and grid[r][n - 1] == grid[n - 1][c]:
                count += 1
    return count
