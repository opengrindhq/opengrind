def min_cost_to_reach(costs: list[int], min_weight: int) -> int:
    # dp[total] is the lowest cost to reach a weight of total or more.
    dp = [0] * (min_weight + 1)
    for total in range(1, min_weight + 1):
        # Buy each item last. What it leaves to reach is never below zero.
        left = [max(0, total - (1 << i)) for i in range(len(costs))]
        ways = [cost + dp[rest] for cost, rest in zip(costs, left)]
        best = min(ways)
        dp[total] = best
    return dp[min_weight]
