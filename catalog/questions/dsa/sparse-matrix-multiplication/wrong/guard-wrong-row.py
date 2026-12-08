def multiply(mat1, mat2):
    m, k, n = len(mat1), len(mat1[0]), len(mat2[0])
    res = [[0] * n for _ in range(m)]
    for i in range(m):
        for x in range(k):
            a = mat1[i][x]
            if a == 0:
                continue
            for j in range(n):
                if mat2[i][j] == 0:
                    continue
                res[i][j] += a * mat2[x][j]
    return res
