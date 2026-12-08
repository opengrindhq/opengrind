def count_right_triangles(grid: list[list[int]]) -> int:
    row_count = [sum(row) for row in grid]
    col_count = [sum(col) for col in zip(*grid)]
    total = 0
    for r, row in enumerate(grid):
        for c, cell in enumerate(row):
            # A one is a corner: its row partners and column partners pair up freely.
            if cell:
                total += (row_count[r] - 1) * (col_count[c] - 1)
    return total
