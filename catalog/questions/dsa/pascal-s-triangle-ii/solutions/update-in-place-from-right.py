def get_row(row_index: int) -> list[int]:
    row = [1] * (row_index + 1)
    for i in range(2, row_index + 1):
        # Right to left: each entry is read before it changes, so it still holds the value from the row above.
        for j in range(i - 1, 0, -1):
            row[j] += row[j - 1]
    return row
