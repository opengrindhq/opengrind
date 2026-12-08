def max_equal_rows_after_flips(matrix: list[list[int]]) -> int:
    # Wrong on purpose: counts only rows that are identical, and never pairs a row with its complement.
    counts = {}
    for row in matrix:
        key = tuple(row)
        counts[key] = counts.get(key, 0) + 1
    return max(counts.values())
