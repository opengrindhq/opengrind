def count_adjacent_ones(grid: list[list[int]]) -> int:
    # Wrong on purpose: for each zero, only the cell to the right and the cell below are checked.
    n, m = len(grid), len(grid[0])
    total = 0
    for i in range(n):
        for j in range(m):
            if grid[i][j] == 0:
                if j + 1 < m and grid[i][j + 1] == 1:
                    total += 1
                if i + 1 < n and grid[i + 1][j] == 1:
                    total += 1
    return total
