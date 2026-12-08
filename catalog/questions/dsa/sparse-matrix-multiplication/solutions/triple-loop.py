def multiply(mat1, mat2):
    m, k, n = len(mat1), len(mat2), len(mat2[0])
    res = [[0] * n for _ in range(m)]
    for i in range(m):
        for j in range(n):
            total = 0
            for x in range(k):
                total += mat1[i][x] * mat2[x][j]
            res[i][j] = total
    return res
