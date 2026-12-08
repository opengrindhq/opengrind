def min_cost_to_reach(costs: list[int], min_weight: int) -> int:
    dp = [0] * (min_weight + 1)
    for total in range(1, min_weight + 1):
        dp[total] = min(c + dp[max(0, total - (1 << i))] for i, c in enumerate(costs))
    return dp[min_weight]
