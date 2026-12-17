def max_profit(prices):
    lowest = prices[0]
    best = 0
    for price in prices:
        lowest = min(lowest, price)
        profit = price - lowest  # the best trade that sells today
        best = max(best, profit)
    return best
