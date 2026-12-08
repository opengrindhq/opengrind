def multiply(mat1, mat2):
    m = len(mat1)
    k = len(mat1[0])
    n = len(mat2[0])
    res = [[0] * k for _ in range(m)]
    for i in range(m):
        for x in range(k):
            a = mat1[i][x]
            for j in range(n):
                res[i][j] += a * mat2[x][j]
    return res
