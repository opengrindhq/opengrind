def kronecker_product(a, b):
    # Wrong on purpose: the column offset uses the row count of B, p, instead of its column count q.
    n, m = len(a), len(a[0])
    p, q = len(b), len(b[0])
    c = [[0] * (m * q) for _ in range(n * p)]
    for i in range(n):
        for j in range(m):
            for k in range(p):
                for l in range(q):
                    c[i * p + k][j * p + l] = a[i][j] * b[k][l]
    return c
