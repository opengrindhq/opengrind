def max_matrix_sum(row_max: list[int], col_max: list[int]) -> int:
    # Wrong on purpose: never checks that the two lists agree on their largest value.
    top = max(max(row_max), max(col_max))
    row_count = [0] * (top + 1)
    col_count = [0] * (top + 1)
    for v in row_max:
        row_count[v] += 1
    for v in col_max:
        col_count[v] += 1
    rows_at_least = len(row_max)
    cols_at_least = len(col_max)
    total = 0
    for t in range(1, top + 1):
        rows_at_least -= row_count[t - 1]
        cols_at_least -= col_count[t - 1]
        total += rows_at_least * cols_at_least
    return total
