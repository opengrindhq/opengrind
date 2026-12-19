def set_zeroes(matrix):
    m, n = len(matrix), len(matrix[0])
    rows, cols = set(), set()
    # Read every zero first. Nothing is changed yet, so every zero seen is one the grid was given.
    for i in range(m):
        for j in range(n):
            if matrix[i][j] == 0:
                rows.add(i)
                cols.add(j)
    # Clear by the sets alone. A zero written here is never read again.
    for i in range(m):
        for j in range(n):
            if i in rows or j in cols:
                matrix[i][j] = 0
