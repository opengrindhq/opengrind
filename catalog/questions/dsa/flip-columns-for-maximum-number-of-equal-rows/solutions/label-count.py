def max_equal_rows_after_flips(matrix: list[list[int]]) -> int:
    counts = {}
    for row in matrix:
        # A 1 in the label marks a column to flip so that every cell of this row equals its first
        # cell. Rows with the same label become constant under the same flips.
        label = tuple(cell ^ row[0] for cell in row)
        counts[label] = counts.get(label, 0) + 1
    return max(counts.values())
