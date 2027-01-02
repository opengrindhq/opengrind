def max_full_rows(matrix: list[list[int]], k: int) -> int:
    best = 0
    for row in matrix:
        # To fill this row, toggle each column where it holds a 0.
        columns = [c for c, cell in enumerate(row) if cell == 0]
        after = [list(other) for other in matrix]
        for other in after:
            for c in columns:
                other[c] = 1 - other[c]
        full = sum(1 for other in after if 0 not in other)
        leftover = k - len(columns)
        odd = leftover % 2
        # Spare toggles cancel only in pairs, two on the same column.
        if leftover >= 0 and odd == 0:
            best = max(best, full)
    return best
