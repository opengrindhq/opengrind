def empty_cells_after_tasks(n: int, rows: list[int], cols: list[int]) -> list[int]:
    marked_rows = [False] * n
    marked_cols = [False] * n
    out = []
    for r, c in zip(rows, cols):
        marked_rows[r] = True
        marked_cols[c] = True
        free_cols = n - sum(marked_cols)
        empty_in_row = [0] * n
        empty = 0
        for i in range(n):
            if not marked_rows[i]:
                empty_in_row[i] = free_cols
            empty += empty_in_row[i]
        out.append(empty)
    return out
