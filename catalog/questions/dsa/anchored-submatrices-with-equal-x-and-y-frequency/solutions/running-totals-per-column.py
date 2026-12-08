def number_of_submatrices(grid: list[list[str]]) -> int:
    rows, cols = len(grid), len(grid[0])
    # For each column: X minus Y, and the X count, over the rectangle from the corner down to the current row.
    diff = [0] * cols
    xs = [0] * cols
    total = 0
    for r in range(rows):
        row_diff = row_x = 0
        for c in range(cols):
            if grid[r][c] == "X":
                row_diff += 1
                row_x += 1
            elif grid[r][c] == "Y":
                row_diff -= 1
            # row_diff and row_x cover this row from the left edge to column c; add them to the rectangle above.
            diff[c] += row_diff
            xs[c] += row_x
            if diff[c] == 0 and xs[c] > 0:
                total += 1
    return total
