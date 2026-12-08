def first_complete_index(arr, mat):
    # Wrong on purpose: only rows are checked, so a column that fills first is never seen.
    m, n = len(mat), len(mat[0])
    row_of = {}
    for r in range(m):
        for c in range(n):
            row_of[mat[r][c]] = r
    row_left = [n] * m
    for step, value in enumerate(arr):
        r = row_of[value]
        row_left[r] -= 1
        if row_left[r] == 0:
            return step
    return -1
