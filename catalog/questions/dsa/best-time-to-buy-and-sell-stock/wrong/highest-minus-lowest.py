def max_profit(prices):
    ordered = sorted(prices)
    return ordered[-1] - ordered[0]
