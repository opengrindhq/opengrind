def empty_cells_after_tasks(n: int, rows: list[int], cols: list[int]) -> list[int]:
    marked_rows = set()
    marked_cols = set()
    out = []
    for r, c in zip(rows, cols):
        marked_rows.add(r)
        marked_cols.add(c)
        free_rows = n - len(marked_rows)
        free_cols = n - len(marked_cols)
        out.append(free_rows * free_cols)
    return out
