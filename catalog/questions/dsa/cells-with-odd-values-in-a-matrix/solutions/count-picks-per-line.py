def odd_cells(m: int, n: int, indices: list[list[int]]) -> int:
    row_picks = [0] * m
    col_picks = [0] * n
    for r, c in indices:
        row_picks[r] += 1
        col_picks[c] += 1
    odd_rows = 0
    for p in row_picks:
        odd_rows += p % 2
    even_rows = m - odd_rows
    odd_cols = 0
    for p in col_picks:
        odd_cols += p % 2
    even_cols = n - odd_cols
    # A cell's value is its row's picks plus its column's picks, so it is odd when exactly one of the two is odd.
    return odd_rows * even_cols + even_rows * odd_cols
