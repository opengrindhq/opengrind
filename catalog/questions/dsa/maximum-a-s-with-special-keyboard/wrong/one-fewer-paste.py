def max_a(n: int) -> int:
    # Wrong on purpose: counts one paste too few in each copy run.
    dp = [0] * (n + 1)
    for i in range(1, n + 1):
        dp[i] = dp[i - 1] + 1
        for j in range(1, i - 2):
            dp[i] = max(dp[i], dp[j] * (i - j - 2))
    return dp[n]
