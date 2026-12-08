def matrix_sum_queries(n, queries):
    rows_fixed = set()
    cols_fixed = set()
    total = 0
    for kind, index, value in reversed(queries):
        if kind == 0:
            if index not in rows_fixed:
                rows_fixed.add(index)
                total += value * (n - len(cols_fixed))
        else:
            if index not in cols_fixed:
                cols_fixed.add(index)
                total += value * (n - len(rows_fixed))
    return total
