def restore_matrix(row_sum: list[int], col_sum: list[int]) -> list[list[int]]:
    rows = list(row_sum)  # what each row still needs
    cols = list(col_sum)  # what each column still needs
    grid = [[0] * len(cols) for _ in rows]
    for i in range(len(rows)):
        for j in range(len(cols)):
            row_needs = rows[i]
            col_needs = cols[j]
            put = min(row_needs, col_needs)
            grid[i][j] = put
            rows[i] -= put
            cols[j] -= put
    return grid
