def minimum_visited_cells(grid: list[list[int]]) -> int:
    # Wrong on purpose: always jump to the reachable cell with the largest number in it.
    m, n = len(grid), len(grid[0])
    i, j = 0, 0
    cells = 1
    while (i, j) != (m - 1, n - 1):
        jump = grid[i][j]
        options = [(grid[i][k], k, i, k) for k in range(j + 1, min(n - 1, j + jump) + 1)]
        options += [(grid[k][j], k, k, j) for k in range(i + 1, min(m - 1, i + jump) + 1)]
        if not options:
            return -1
        _, _, i, j = max(options)
        cells += 1
    return cells
