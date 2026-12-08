def count_right_triangles(grid: list[list[int]]) -> int:
    # Wrong on purpose: the corner is never taken out of its own column, so a lonely corner still gets a partner.
    row_count = [sum(row) for row in grid]
    col_count = [sum(col) for col in zip(*grid)]
    total = 0
    for r, row in enumerate(grid):
        for c, cell in enumerate(row):
            if cell:
                total += (row_count[r] - 1) * col_count[c]
    return total
