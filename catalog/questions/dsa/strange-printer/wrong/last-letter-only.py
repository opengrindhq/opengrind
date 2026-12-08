def strange_printer(s):
    # Wrong on purpose: a turn is shared only when the first and last letters of the stretch match.
    n = len(s)
    dp = [[0] * n for _ in range(n)]
    for i in range(n - 1, -1, -1):
        dp[i][i] = 1
        for j in range(i + 1, n):
            dp[i][j] = dp[i][j - 1] + 1
            if s[i] == s[j]:
                dp[i][j] = min(dp[i][j], dp[i][j - 1])
    return dp[0][n - 1]
