def max_equal_rows_after_flips(matrix: list[list[int]]) -> int:
    # Wrong on purpose: only groups the rows that match the first row, and ignores every other group.
    first = tuple(x ^ matrix[0][0] for x in matrix[0])
    count = 0
    for row in matrix:
        if tuple(x ^ row[0] for x in row) == first:
            count += 1
    return count
