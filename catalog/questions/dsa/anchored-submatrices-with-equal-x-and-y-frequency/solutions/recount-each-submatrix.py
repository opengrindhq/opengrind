def number_of_submatrices(grid: list[list[str]]) -> int:
    rows, cols = len(grid), len(grid[0])
    total = 0
    for r in range(rows):
        for c in range(cols):
            x = y = 0
            # Recount every cell of the submatrix from the corner down to (r, c).
            for i in range(r + 1):
                for j in range(c + 1):
                    if grid[i][j] == "X":
                        x += 1
                    elif grid[i][j] == "Y":
                        y += 1
            if x == y and x > 0:
                total += 1
    return total
