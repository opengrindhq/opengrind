def is_possible_to_cut_path(grid: list[list[int]]) -> bool:
    m, n = len(grid), len(grid[0])
    # from_start[i][j]: a route of 1s reaches cell (i, j) from the top-left corner.
    from_start = [[False] * n for _ in range(m)]
    for i in range(m):
        for j in range(n):
            if grid[i][j] == 1:
                if i == 0 and j == 0:
                    from_start[i][j] = True
                else:
                    above = i > 0 and from_start[i - 1][j]
                    left = j > 0 and from_start[i][j - 1]
                    from_start[i][j] = above or left
    if not from_start[m - 1][n - 1]:
        return True
    # to_end[row][col]: a route of 1s runs from cell (row, col) to the bottom-right corner.
    to_end = [[False] * n for _ in range(m)]
    for row in range(m - 1, -1, -1):
        for col in range(n - 1, -1, -1):
            if grid[row][col] == 1:
                if row == m - 1 and col == n - 1:
                    to_end[row][col] = True
                else:
                    below = row < m - 1 and to_end[row + 1][col]
                    right = col < n - 1 and to_end[row][col + 1]
                    to_end[row][col] = below or right
    # Every route takes exactly one cell from each diagonal i + j = d, so gather the route cells of each diagonal.
    route_cells = [[] for _ in range(m + n - 1)]
    for i in range(m):
        for j in range(n):
            if from_start[i][j] and to_end[i][j]:
                route_cells[i + j].append((i, j))
    # A diagonal with one route cell holds the cut. The corners sit on the first and last diagonals, so skip those.
    for d in range(1, m + n - 2):
        count = len(route_cells[d])
        if count == 1:
            return True
    return False
