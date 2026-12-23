def max_satisfaction(satisfaction: list[int]) -> int:
    satisfaction.sort()
    n = len(satisfaction)
    unreachable = float("-inf")
    # dp[t]: the best score for exactly t of the dishes seen so far.
    dp = [unreachable] * (n + 1)
    dp[0] = 0
    for score in satisfaction:
        for t in range(n, 0, -1):
            before = dp[t - 1]
            without = dp[t]
            if before != unreachable:
                gain = t * score
                val = before + gain
                if val > without:
                    dp[t] = val
    best = max(dp)
    return best if best > 0 else 0
