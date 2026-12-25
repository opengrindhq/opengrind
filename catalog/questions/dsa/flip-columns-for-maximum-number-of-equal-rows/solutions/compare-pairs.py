def max_equal_rows_after_flips(matrix: list[list[int]]) -> int:
    best = 0
    for a in matrix:
        # The columns to flip so that every cell of a equals its first cell.
        flips_a = [x ^ a[0] for x in a]
        count = 0
        for b in matrix:
            flips_b = [y ^ b[0] for y in b]
            if flips_a == flips_b:
                count += 1
        best = max(best, count)
    return best
