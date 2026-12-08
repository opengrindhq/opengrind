def num_special(mat: list[list[int]]) -> int:
    m, n = len(mat), len(mat[0])
    row_ones = [sum(row) for row in mat]
    col_ones = [0] * n
    for row in mat:
        for j, v in enumerate(row):
            col_ones[j] += v
    return sum(
        1
        for i in range(m)
        for j in range(n)
        if mat[i][j] == 1 and row_ones[i] == 1 and col_ones[j] == 1
    )
