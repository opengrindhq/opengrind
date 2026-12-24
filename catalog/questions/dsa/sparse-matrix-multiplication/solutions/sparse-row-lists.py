def multiply(mat1, mat2):
    m, k, n = len(mat1), len(mat1[0]), len(mat2[0])
    nonzero = [[] for _ in range(k)]
    for x in range(k):
        for j in range(n):
            if mat2[x][j] != 0:
                nonzero[x].append((j, mat2[x][j]))

    res = [[0] * n for _ in range(m)]
    for i in range(m):
        for x in range(k):
            a = mat1[i][x]
            if a == 0:
                continue
            for j, b in nonzero[x]:
                res[i][j] += a * b
    return res
