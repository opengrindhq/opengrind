def max_profit(prices):
    return sum(max(0, prices[day] - prices[day - 1]) for day in range(1, len(prices)))
