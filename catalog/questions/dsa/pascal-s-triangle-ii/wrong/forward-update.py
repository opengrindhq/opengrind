def get_row(row_index: int) -> list[int]:
    # Wrong on purpose: left to right, the entry on the left has already changed in this pass.
    row = [1] * (row_index + 1)
    for i in range(2, row_index + 1):
        for j in range(1, i):
            old = row[j]
            left = row[j - 1]
            row[j] = old + left
    return row
