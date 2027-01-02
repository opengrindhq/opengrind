def max_full_rows(matrix: list[list[int]], k: int) -> int:
    counts = {}
    for row in matrix:
        key = tuple(row)
        counts[key] = counts.get(key, 0) + 1
    best = 0
    for pattern, copies in counts.items():
        zeros = pattern.count(0)
        leftover = k - zeros
        odd = leftover % 2
        # Spare toggles cancel only in pairs, two on the same column.
        if leftover >= 0 and odd == 0:
            best = max(best, copies)
    return best
