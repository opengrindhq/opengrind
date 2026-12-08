def empty_cells_after_tasks(n: int, rows: list[int], cols: list[int]) -> list[int]:
    # Wrong on purpose: the crossing cells of a touched row and column are subtracted twice.
    marked_rows = set()
    marked_cols = set()
    out = []
    for r, c in zip(rows, cols):
        marked_rows.add(r)
        marked_cols.add(c)
        out.append(n * n - len(marked_rows) * n - len(marked_cols) * n)
    return out
