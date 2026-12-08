def mct_from_leaf_values(arr):
    n = len(arr)
    largest = [[0] * n for _ in range(n)]
    for i in range(n):
        top = 0
        for j in range(i, n):
            top = max(top, arr[j])
            largest[i][j] = top
    best = [[0] * n for _ in range(n)]
    for length in range(2, n + 1):
        for i in range(n - length + 1):
            j = i + length - 1
            best[i][j] = min(
                best[i][k] + best[k + 1][j] + largest[i][k] * largest[k + 1][j]
                for k in range(i, j)
            )
    return best[0][n - 1]
