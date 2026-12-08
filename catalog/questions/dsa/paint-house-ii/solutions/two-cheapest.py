def min_paint_cost(costs: list[list[int]]) -> int:
    # The previous house's cheapest total, its color, and the cheapest total in any other color.
    low, low_color, second = 0, -1, 0
    for row in costs:
        dp = [cost + (second if c == low_color else low) for c, cost in enumerate(row)]
        low_color = min(range(len(dp)), key=dp.__getitem__)
        low = dp[low_color]
        second = min(dp[c] for c in range(len(dp)) if c != low_color)
    return low
