def num_special(mat: list[list[int]]) -> int:
    m, n = len(mat), len(mat[0])
    row_ones = [0] * m
    col_ones = [0] * n
    # First pass: each 1 adds one to its row's count and one to its column's.
    for i in range(m):
        for j in range(n):
            row_ones[i] += mat[i][j]
            col_ones[j] += mat[i][j]
    # Second pass: a 1 is special when both of its counts are only itself.
    count = 0
    for i in range(m):
        for j in range(n):
            if mat[i][j] == 1:
                in_row, in_col = row_ones[i], col_ones[j]
                if in_row == 1 and in_col == 1:
                    count += 1
    return count
