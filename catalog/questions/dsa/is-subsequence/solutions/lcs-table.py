def is_subsequence(s, t):
    n, m = len(s), len(t)
    # lcs[i][j]: the most letters shared, in order, by the first i letters of s and the first j of t.
    lcs = [[0] * (m + 1) for _ in range(n + 1)]
    for i in range(1, n + 1):
        a = s[i - 1]
        for j in range(1, m + 1):
            b = t[j - 1]
            diag, up, left = lcs[i - 1][j - 1], lcs[i - 1][j], lcs[i][j - 1]
            if a == b:
                most = diag + 1
            else:
                most = max(up, left)
            lcs[i][j] = most
    return lcs[n][m] == n
