def heads_probability(prob: list[float], target: int) -> float:
    n = len(prob)
    dp = [1.0] + [0.0] * n
    for p in prob:
        # High to low, so dp[j - 1] still holds the count from before this coin.
        for j in range(n, 0, -1):
            dp[j] = dp[j] * (1 - p) + dp[j - 1] * p
        dp[0] *= 1 - p
    return dp[target]
