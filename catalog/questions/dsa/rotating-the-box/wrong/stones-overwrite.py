def rotate_the_box(box_grid: list[list[str]]) -> list[list[str]]:
    # Wrong on purpose: the landing spot never moves, so stones in one stretch land on the same cell.
    m, n = len(box_grid), len(box_grid[0])
    result = [["."] * m for _ in range(n)]
    for r in range(m):
        free = n - 1
        for c in range(n - 1, -1, -1):
            cell = box_grid[r][c]
            if cell == "*":
                result[c][m - 1 - r] = "*"
                free = c - 1
            elif cell == "#":
                result[free][m - 1 - r] = "#"
    return result
