def min_moves(arr: list[int]) -> int:
    n = len(arr)
    INF = 10 ** 9
    f = [[0] * n for _ in range(n)]
    s = [[0] * n for _ in range(n)]
    u = [[INF] * n for _ in range(n)]
    p = [[INF] * n for _ in range(n)]

    def clear(a, b):
        return 0 if a > b else f[a][b]

    for length in range(1, n + 1):
        for i in range(n - length + 1):
            j = i + length - 1
            if i < j:
                best = clear(i + 1, j - 1)
                for k in range(i + 1, j):
                    best = min(best, clear(i + 1, k - 1) + u[k][j])
                s[i][j] = best
            best = INF
            for l in range(i, j):
                if arr[l] == arr[i]:
                    best = min(best, s[i][l] + clear(l + 1, j - 1))
            u[i][j] = best
            if i == j:
                p[i][j] = 1
            elif arr[i] == arr[j]:
                p[i][j] = 1 + s[i][j]
            best = INF
            for k in range(i, j + 1):
                best = min(best, p[i][k] + clear(k + 1, j))
            f[i][j] = best
    return f[0][n - 1]
