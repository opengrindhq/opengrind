def kronecker_product(a: list[list[int]], b: list[list[int]]) -> list[list[int]]:
    n, m = len(a), len(a[0])
    p, q = len(b), len(b[0])
    c = [[0] * (m * q) for _ in range(n * p)]
    for i in range(n):
        for j in range(m):
            # The block for a[i][j] starts below i blocks and to the right of j blocks.
            top, left = i * p, j * q
            for k in range(p):
                for l in range(q):
                    c[top + k][left + l] = a[i][j] * b[k][l]
    return c
