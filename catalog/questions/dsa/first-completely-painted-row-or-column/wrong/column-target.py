def first_complete_index(arr, mat):
    # Wrong on purpose: every column is counted as n cells long, the row length, not m.
    m, n = len(mat), len(mat[0])
    where = {}
    for r in range(m):
        for c in range(n):
            where[mat[r][c]] = (r, c)
    row_left = [n] * m
    col_left = [n] * n
    for step, value in enumerate(arr):
        r, c = where[value]
        row_left[r] -= 1
        col_left[c] -= 1
        if row_left[r] == 0 or col_left[c] == 0:
            return step
    return -1
