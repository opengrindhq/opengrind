def get_row(row_index: int) -> list[int]:
    row = [1] * (row_index + 1)
    for i in range(2, row_index + 1):
        # Right to left: the entry on the left has not changed yet, so it still holds the row above.
        for j in range(i - 1, 0, -1):
            old = row[j]
            left = row[j - 1]
            row[j] = old + left
    return row
