def matrix_sum_queries(n: int, queries: list[list[int]]) -> int:
    rows_fixed = set()
    cols_fixed = set()
    total = 0
    for kind, index, value in reversed(queries):
        if kind == 0:
            if index not in rows_fixed:
                rows_fixed.add(index)
                free = n - len(cols_fixed)  # the rest of this row belongs to later column queries
                total += value * free
        else:
            if index not in cols_fixed:
                cols_fixed.add(index)
                free = n - len(rows_fixed)  # the rest of this column belongs to later row queries
                total += value * free
    return total
