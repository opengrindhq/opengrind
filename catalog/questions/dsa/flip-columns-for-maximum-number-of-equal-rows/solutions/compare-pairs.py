def max_equal_rows_after_flips(matrix: list[list[int]]) -> int:
    best = 0
    for a in matrix:
        # Count the rows that match a once each is flipped relative to its first cell.
        count = 0
        for b in matrix:
            if all(x ^ a[0] == y ^ b[0] for x, y in zip(a, b)):
                count += 1
        best = max(best, count)
    return best
