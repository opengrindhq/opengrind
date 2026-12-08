def max_equal_rows_after_flips(matrix: list[list[int]]) -> int:
    counts = {}
    for row in matrix:
        # Flipping the columns that make this row constant is the same as flipping the cells of
        # this row until its first cell is 0. Rows that share this label can be made constant together.
        label = tuple(cell ^ row[0] for cell in row)
        counts[label] = counts.get(label, 0) + 1
    return max(counts.values())
