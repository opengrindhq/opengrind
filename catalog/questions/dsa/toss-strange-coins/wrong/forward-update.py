def heads_probability(prob: list[float], target: int) -> float:
    # Wrong on purpose: counts are updated low to high, so dp[j - 1] already includes this coin.
    dp = [1.0] + [0.0] * len(prob)
    for p in prob:
        for j in range(len(prob) + 1):
            dp[j] = dp[j] * (1 - p) + (dp[j - 1] * p if j > 0 else 0.0)
    return dp[target]
