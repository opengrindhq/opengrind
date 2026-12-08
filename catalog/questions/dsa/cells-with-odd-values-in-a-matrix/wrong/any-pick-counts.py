def odd_cells(m: int, n: int, indices: list[list[int]]) -> int:
    # Wrong on purpose: treats every row or column with at least one pick as odd.
    row_picks = [0] * m
    col_picks = [0] * n
    for r, c in indices:
        row_picks[r] += 1
        col_picks[c] += 1
    rows = sum(1 for p in row_picks if p > 0)
    cols = sum(1 for p in col_picks if p > 0)
    return rows * (n - cols) + (m - rows) * cols
