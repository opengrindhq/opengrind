def num_special(mat: list[list[int]]) -> int:
    m, n = len(mat), len(mat[0])
    count = 0
    for i in range(m):
        for j in range(n):
            if mat[i][j] != 1:
                continue
            row_alone = all(mat[i][k] == 0 for k in range(n) if k != j)
            col_alone = all(mat[k][j] == 0 for k in range(m) if k != i)
            if row_alone and col_alone:
                count += 1
    return count
