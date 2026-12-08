def first_complete_index(arr, mat):
    m, n = len(mat), len(mat[0])
    where = {}
    for r in range(m):
        for c in range(n):
            where[mat[r][c]] = (r, c)
    row_left = [n] * m  # unpainted cells left in each row
    col_left = [m] * n  # unpainted cells left in each column
    for step, value in enumerate(arr):
        r, c = where[value]
        row_left[r] -= 1
        col_left[c] -= 1
        if row_left[r] == 0 or col_left[c] == 0:
            return step
    return -1
