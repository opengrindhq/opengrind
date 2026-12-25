def first_complete_index(arr, mat):
    m, n = len(mat), len(mat[0])
    where = {}
    for r in range(m):
        for c in range(n):
            where[mat[r][c]] = (r, c)
    painted = [[False] * n for _ in range(m)]
    for step, value in enumerate(arr):
        r, c = where[value]
        painted[r][c] = True
        # Only the row and column of the new cell can have just become full: check them.
        if all(painted[r]) or all(painted[i][c] for i in range(m)):
            return step
    return -1
