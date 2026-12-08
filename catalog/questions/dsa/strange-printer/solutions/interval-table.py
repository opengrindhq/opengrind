def strange_printer(s: str) -> int:
    n = len(s)
    # dp[i][j] is the fewest turns that leave s[i..j] on the strip.
    dp = [[0] * n for _ in range(n)]
    for i in range(n - 1, -1, -1):
        dp[i][i] = 1
        for j in range(i + 1, n):
            best = dp[i][j - 1] + 1  # print s[j] in its own turn
            for k in range(i, j):
                if s[k] == s[j]:
                    # One turn covers s[k..j]; the stretch between them is printed separately.
                    inner = dp[k + 1][j - 1] if k + 1 <= j - 1 else 0
                    best = min(best, dp[i][k] + inner)
            dp[i][j] = best
    return dp[0][n - 1]
