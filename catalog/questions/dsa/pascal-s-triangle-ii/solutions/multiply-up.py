def get_row(row_index: int) -> list[int]:
    row = [1] * (row_index + 1)
    for k in range(1, row_index + 1):
        # The division is always exact, so integer division loses nothing.
        row[k] = row[k - 1] * (row_index - k + 1) // k
    return row
