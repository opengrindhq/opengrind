def rotate_the_box(box_grid: list[list[str]]) -> list[list[str]]:
    # Wrong on purpose: obstacles are copied across but never stop a stone.
    m, n = len(box_grid), len(box_grid[0])
    result = [["."] * m for _ in range(n)]
    for r in range(m):
        free = n - 1
        for c in range(n - 1, -1, -1):
            cell = box_grid[r][c]
            if cell == "*":
                result[c][m - 1 - r] = "*"
            elif cell == "#":
                result[free][m - 1 - r] = "#"
                free -= 1
    return result
