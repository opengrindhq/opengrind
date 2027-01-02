def lex_smallest_path(grid: list[list[int]]) -> list[list[int]]:
    n = len(grid)
    m = len(grid[0])
    # ok[r][c]: can a route from (r, c) still reach the finish?
    ok = [[False] * m for _ in range(n)]
    for r in range(n - 1, -1, -1):
        for c in range(m - 1, -1, -1):
            if grid[r][c]:
                continue
            right = c + 1 < m and ok[r][c + 1]
            down = r + 1 < n and ok[r + 1][c]
            if r == n - 1 and c == m - 1:
                ok[r][c] = True  # the finish reaches itself
            else:
                ok[r][c] = right or down
    if not ok[0][0]:
        return [[-1, -1]]
    row, col = 0, 0
    path = [[0, 0]]
    while (row, col) != (n - 1, m - 1):
        if col + 1 < m and ok[row][col + 1]:  # right is the smaller next cell
            col += 1
        else:
            row += 1
        path.append([row, col])
    return path
