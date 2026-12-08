def range_add_queries(n, queries):
    mat = [[0] * n for _ in range(n)]
    for r1, c1, r2, c2 in queries:
        for r in range(r1, r2 + 1):
            for c in range(c1, c2 + 1):
                mat[r][c] += 1
    return mat
