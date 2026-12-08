def max_satisfaction(satisfaction: list[int]) -> int:
    satisfaction.sort()
    n = len(satisfaction)
    dp = [float("-inf")] * (n + 1)
    dp[0] = 0
    for score in satisfaction:
        for t in range(n, 0, -1):
            if dp[t - 1] != float("-inf"):
                val = dp[t - 1] + t * score
                if val > dp[t]:
                    dp[t] = val
    best = max(dp)
    return best if best > 0 else 0
