def multiply(mat1, mat2):
    m, n = len(mat1), len(mat2[0])
    nonzero_of_row = [[(j, v) for j, v in enumerate(row) if v != 0] for row in mat2]
    res = [[0] * n for _ in range(m)]
    for i in range(m):
        for x, a in enumerate(mat1[i]):
            if a == 0:
                continue
            for j, b in nonzero_of_row[x]:
                res[i][j] += a * b
    return res
