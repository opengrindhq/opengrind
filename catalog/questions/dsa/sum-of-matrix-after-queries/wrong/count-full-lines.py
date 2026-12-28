def matrix_sum_queries(n: int, queries: list[list[int]]) -> int:
    # Wrong on purpose: each new row or column counts at full length, ignoring cells the other kind already fixed.
    rows_fixed = set()
    cols_fixed = set()
    total = 0
    for kind, index, value in reversed(queries):
        if kind == 0:
            if index not in rows_fixed:
                rows_fixed.add(index)
                total += value * n
        else:
            if index not in cols_fixed:
                cols_fixed.add(index)
                total += value * n
    return total
