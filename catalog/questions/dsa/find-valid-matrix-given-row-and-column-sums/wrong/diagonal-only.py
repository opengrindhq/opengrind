def restore_matrix(row_sum: list[int], col_sum: list[int]) -> list[list[int]]:
    # Wrong on purpose: only the cells on the diagonal are filled, as if each row paired with one column.
    grid = [[0] * len(col_sum) for _ in row_sum]
    for i in range(min(len(row_sum), len(col_sum))):
        grid[i][i] = min(row_sum[i], col_sum[i])
    return grid
