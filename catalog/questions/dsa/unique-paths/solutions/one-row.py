def unique_paths(m: int, n: int) -> int:
    # row holds one row of the table: the top row first, one route into each cell.
    row = [1] * n
    for r in range(1, m):
        for c in range(1, n):
            above = row[c]  # not yet written this pass: still the row above's count
            left = row[c - 1]  # already written this pass: this row's count
            row[c] = above + left
    return row[n - 1]
