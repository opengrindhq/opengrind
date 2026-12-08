def odd_cells(m: int, n: int, indices: list[list[int]]) -> int:
    row_picks = [0] * m
    col_picks = [0] * n
    for r, c in indices:
        row_picks[r] += 1
        col_picks[c] += 1
    odd_rows = sum(p % 2 for p in row_picks)
    odd_cols = sum(p % 2 for p in col_picks)
    # A cell's value is its row count plus its column count, so it is odd when exactly one of them is odd.
    return odd_rows * (n - odd_cols) + (m - odd_rows) * odd_cols
