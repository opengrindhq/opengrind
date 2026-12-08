def max_matrix_sum(row_max: list[int], col_max: list[int]) -> int:
    if max(row_max) != max(col_max):
        return -1
    total = 0
    for r in row_max:
        for c in col_max:
            total += min(r, c)
    return total
