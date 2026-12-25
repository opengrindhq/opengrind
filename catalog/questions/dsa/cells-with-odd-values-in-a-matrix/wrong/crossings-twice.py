def odd_cells(m: int, n: int, indices: list[list[int]]) -> int:
    # Wrong on purpose: adds every odd row's cells and every odd column's cells, so a cell on both counts twice, though it is even.
    row_picks = [0] * m
    col_picks = [0] * n
    for r, c in indices:
        row_picks[r] += 1
        col_picks[c] += 1
    odd_rows = sum(p % 2 for p in row_picks)
    odd_cols = sum(p % 2 for p in col_picks)
    return odd_rows * n + odd_cols * m
