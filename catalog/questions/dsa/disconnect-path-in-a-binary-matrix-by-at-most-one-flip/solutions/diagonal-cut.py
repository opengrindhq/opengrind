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
                    from_start[i][j] = (i > 0 and from_start[i - 1][j]) or (j > 0 and from_start[i][j - 1])
    if not from_start[m - 1][n - 1]:
        return True
    # to_end[i][j]: a route of 1s runs from cell (i, j) to the bottom-right corner.
    to_end = [[False] * n for _ in range(m)]
    for i in range(m - 1, -1, -1):
        for j in range(n - 1, -1, -1):
            if grid[i][j] == 1:
                if i == m - 1 and j == n - 1:
                    to_end[i][j] = True
                else:
                    to_end[i][j] = (i < m - 1 and to_end[i + 1][j]) or (j < n - 1 and to_end[i][j + 1])
    # Every route takes exactly one cell from each diagonal i + j = d, so count the route cells on each diagonal.
    count = [0] * (m + n - 1)
    for i in range(m):
        for j in range(n):
            if from_start[i][j] and to_end[i][j]:
                count[i + j] += 1
    # A diagonal with one route cell holds the cut. The corners sit on the first and last diagonals, so skip those.
    return any(count[d] == 1 for d in range(1, m + n - 2))
