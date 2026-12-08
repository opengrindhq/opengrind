def restore_matrix(row_sum: list[int], col_sum: list[int]) -> list[list[int]]:
    # Wrong on purpose: the row's remaining total goes down, but the column's remaining total is never reduced.
    rows = list(row_sum)
    grid = [[0] * len(col_sum) for _ in row_sum]
    for i in range(len(rows)):
        for j in range(len(col_sum)):
            put = min(rows[i], col_sum[j])
            grid[i][j] = put
            rows[i] -= put
    return grid
