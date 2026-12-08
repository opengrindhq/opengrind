def get_row(row_index: int) -> list[int]:
    # Wrong on purpose: the product is taken in 32 bits before the division, so it wraps for the largest rows.
    row = [1] * (row_index + 1)
    for k in range(1, row_index + 1):
        product = row[k - 1] * (row_index - k + 1)
        product = (product + 2**31) % 2**32 - 2**31
        row[k] = product // k
    return row
