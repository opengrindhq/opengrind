def get_row(row_index: int) -> list[int]:
    row = [1] * (row_index + 1)
    for k in range(1, row_index + 1):
        before = row[k - 1]
        choices = row_index - k + 1
        product = before * choices
        # The division is always exact, so integer division loses nothing.
        entry = product // k
        row[k] = entry
    return row
