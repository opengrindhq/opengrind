def rotate_the_box(box_grid: list[list[str]]) -> list[list[str]]:
    m, n = len(box_grid), len(box_grid[0])
    result = [["."] * m for _ in range(n)]
    for r in range(m):
        # The lowest spot the next stone in this row can reach, counting from the floor end.
        free = n - 1
        for c in range(n - 1, -1, -1):
            cell = box_grid[r][c]
            if cell == "*":
                result[c][m - 1 - r] = "*"
                free = c - 1
            elif cell == "#":
                result[free][m - 1 - r] = "#"
                free -= 1
    return result
