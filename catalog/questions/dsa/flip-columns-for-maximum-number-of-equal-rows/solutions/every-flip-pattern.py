def max_equal_rows_after_flips(matrix: list[list[int]]) -> int:
    n = len(matrix[0])
    best = 0
    # Try every set of columns to flip: bit j of mask means column j is flipped.
    for mask in range(1 << n):
        constant = 0
        for row in matrix:
            cells = {cell ^ (mask >> j & 1) for j, cell in enumerate(row)}
            if len(cells) == 1:
                constant += 1
        best = max(best, constant)
    return best
