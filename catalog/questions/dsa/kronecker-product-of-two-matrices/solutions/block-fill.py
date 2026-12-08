def kronecker_product(a: list[list[int]], b: list[list[int]]) -> list[list[int]]:
    n, m = len(a), len(a[0])
    p, q = len(b), len(b[0])
    c = [[0] * (m * q) for _ in range(n * p)]
    for i in range(n):
        for j in range(m):
            for k in range(p):
                for l in range(q):
                    c[i * p + k][j * q + l] = a[i][j] * b[k][l]
    return c
