def kronecker_product(a, b):
    # Wrong on purpose: left uses p, the number of rows of b, instead of q, its number of columns.
    n, m = len(a), len(a[0])
    p, q = len(b), len(b[0])
    c = [[0] * (m * q) for _ in range(n * p)]
    for i in range(n):
        for j in range(m):
            top, left = i * p, j * p
            for k in range(p):
                for l in range(q):
                    c[top + k][left + l] = a[i][j] * b[k][l]
    return c
