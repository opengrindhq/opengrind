def maximum_minimum_path(grid: list[list[int]]) -> int:
    # Wrong on purpose: always steps to the largest unvisited neighbour, and gives up when stuck.
    m, n = len(grid), len(grid[0])
    i, j = 0, 0
    visited = {(0, 0)}
    lowest = grid[0][0]
    while (i, j) != (m - 1, n - 1):
        options = []
        for x, y in ((i + 1, j), (i - 1, j), (i, j + 1), (i, j - 1)):
            if 0 <= x < m and 0 <= y < n and (x, y) not in visited:
                options.append((grid[x][y], x, y))
        if not options:
            return -1
        value, i, j = max(options)
        visited.add((i, j))
        lowest = min(lowest, value)
    return lowest
