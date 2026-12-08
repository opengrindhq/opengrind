def set_zeroes(matrix):
    # Wrong on purpose: clears a row and column the moment a zero is seen, so cleared cells look like zeros.
    m, n = len(matrix), len(matrix[0])
    for i in range(m):
        for j in range(n):
            if matrix[i][j] == 0:
                for k in range(n):
                    matrix[i][k] = 0
                for k in range(m):
                    matrix[k][j] = 0
