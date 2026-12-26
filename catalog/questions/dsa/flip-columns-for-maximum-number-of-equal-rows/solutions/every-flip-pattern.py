def max_equal_rows_after_flips(matrix: list[list[int]]) -> int:
    n = len(matrix[0])
    best = 0
    # Try every set of columns to flip: bit j of mask means column j is flipped.
    for mask in range(1 << n):
        chosen = [j for j in range(n) if mask >> j & 1]
        flipped = [[cell ^ (mask >> j & 1) for j, cell in enumerate(row)] for row in matrix]
        constant = 0
        for row in flipped:
            if len(set(row)) == 1:
                constant += 1
        best = max(best, constant)
    return best
