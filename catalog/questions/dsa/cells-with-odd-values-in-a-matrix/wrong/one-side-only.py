def odd_cells(m: int, n: int, indices: list[list[int]]) -> int:
    # Wrong on purpose: counts only odd rows with even columns, and leaves out even rows with odd columns.
    row_picks = [0] * m
    col_picks = [0] * n
    for r, c in indices:
        row_picks[r] += 1
        col_picks[c] += 1
    odd_rows = sum(p % 2 for p in row_picks)
    even_cols = sum(1 for p in col_picks if p % 2 == 0)
    return odd_rows * even_cols
