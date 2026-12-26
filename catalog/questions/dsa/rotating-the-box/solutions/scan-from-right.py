def rotate_the_box(box_grid: list[list[str]]) -> list[list[str]]:
    m, n = len(box_grid), len(box_grid[0])
    result = [["."] * m for _ in range(n)]
    for r in range(m):
        # Row r of the crate becomes this column of the result.
        column = m - 1 - r
        # The lowest spot the next stone in this row can reach, counting from the floor end.
        free_spot = n - 1
        for c in range(n - 1, -1, -1):
            cell = box_grid[r][c]
            if cell == "*":
                result[c][column] = "*"
                free_spot = c - 1
            elif cell == "#":
                result[free_spot][column] = "#"
                free_spot -= 1
    return result
