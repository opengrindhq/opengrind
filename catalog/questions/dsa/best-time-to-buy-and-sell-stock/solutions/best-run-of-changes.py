def max_profit(prices):
    best = 0
    run = 0
    for day in range(1, len(prices)):
        run = max(0, run + prices[day] - prices[day - 1])
        best = max(best, run)
    return best
