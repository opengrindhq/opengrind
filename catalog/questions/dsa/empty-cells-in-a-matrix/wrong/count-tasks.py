def empty_cells_after_tasks(n: int, rows: list[int], cols: list[int]) -> list[int]:
    # Wrong on purpose: counts tasks instead of distinct lines, so a repeated row or column is counted twice.
    out = []
    for t in range(1, len(rows) + 1):
        left = n - t
        out.append(left * left)
    return out
