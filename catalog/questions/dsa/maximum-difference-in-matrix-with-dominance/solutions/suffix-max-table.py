def max_difference(mat: list[list[int]]) -> int:
    n = len(mat)
    NEG = -10**9
    # best[i][j] is the largest value in rows at or below i and columns at or right of j.
    best = [[NEG] * (n + 1) for _ in range(n + 1)]
    for i in range(n - 1, -1, -1):
        for j in range(n - 1, -1, -1):
            best[i][j] = max(mat[i][j], best[i + 1][j], best[i][j + 1])
    ans = NEG
    for c in range(n - 1):
        for d in range(n - 1):
            ans = max(ans, best[c + 1][d + 1] - mat[c][d])
    return ans
