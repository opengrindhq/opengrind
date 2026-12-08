def min_paint_cost(costs: list[list[int]]) -> int:
    k = len(costs[0])
    dp = [0] * k
    for row in costs:
        # Each color looks at every other color of the house before.
        dp = [row[c] + min(dp[p] for p in range(k) if p != c) for c in range(k)]
    return min(dp)
