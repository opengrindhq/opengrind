def strange_printer(s: str) -> int:
    n = len(s)
    # dp[i][j] is the fewest turns that leave s[i..j] on the strip.
    dp = [[0] * n for _ in range(n)]
    for i in range(n - 1, -1, -1):
        dp[i][i] = 1
        for j in range(i + 1, n):
            rest = dp[i][j - 1]
            alone = rest + 1  # print s[j] in its own turn
            best = alone
            for k in range(i, j):
                if s[k] == s[j]:
                    # The turn that prints s[k] runs on to j. The letters between go on top of it.
                    before = dp[i][k]
                    between = dp[k + 1][j - 1] if k + 1 <= j - 1 else 0
                    shared = before + between
                    best = min(best, shared)
            dp[i][j] = best
    return dp[0][n - 1]
