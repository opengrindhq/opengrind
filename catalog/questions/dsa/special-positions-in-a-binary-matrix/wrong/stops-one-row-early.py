def num_special(mat: list[list[int]]) -> int:
    # Wrong on purpose: the column counts leave out the last row.
    m, n = len(mat), len(mat[0])
    row_ones = [sum(row) for row in mat]
    col_ones = [sum(mat[i][j] for i in range(m - 1)) for j in range(n)]
    return sum(
        1
        for i in range(m)
        for j in range(n)
        if mat[i][j] == 1 and row_ones[i] == 1 and col_ones[j] == 1
    )
