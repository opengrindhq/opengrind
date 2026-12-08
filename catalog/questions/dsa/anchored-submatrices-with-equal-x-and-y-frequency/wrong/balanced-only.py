def number_of_submatrices(grid: list[list[str]]) -> int:
    # Wrong on purpose: counts every balanced submatrix, including the ones with no X at all.
    rows, cols = len(grid), len(grid[0])
    diff = [0] * cols
    total = 0
    for r in range(rows):
        row_diff = 0
        for c in range(cols):
            if grid[r][c] == "X":
                row_diff += 1
            elif grid[r][c] == "Y":
                row_diff -= 1
            diff[c] += row_diff
            if diff[c] == 0:
                total += 1
    return total
