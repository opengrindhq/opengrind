def lex_smallest_path(grid: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: go right whenever possible, otherwise down, and never look ahead.
    n = len(grid)
    m = len(grid[0])
    r, c = 0, 0
    path = [[0, 0]]
    while (r, c) != (n - 1, m - 1):
        if c + 1 < m and grid[r][c + 1] == 0:
            c += 1
        elif r + 1 < n and grid[r + 1][c] == 0:
            r += 1
        else:
            return [[-1, -1]]
        path.append([r, c])
    return path
