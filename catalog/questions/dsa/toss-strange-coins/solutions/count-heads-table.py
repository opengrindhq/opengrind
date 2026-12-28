def heads_probability(prob: list[float], target: int) -> float:
    n = len(prob)
    # dp[j] is the chance of exactly j heads among the coins added so far.
    dp = [1.0] + [0.0] * n
    for p in prob:
        q = 1 - p
        # High to low, so dp[j - 1] still holds the chance from before this coin.
        for j in range(n, 0, -1):
            tails = dp[j] * q  # already j heads, and this coin lands tails
            heads = dp[j - 1] * p  # one head short, and this coin lands heads
            dp[j] = tails + heads
        dp[0] *= q
    return dp[target]
