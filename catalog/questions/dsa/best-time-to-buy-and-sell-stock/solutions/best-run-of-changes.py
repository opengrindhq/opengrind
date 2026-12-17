def max_profit(prices):
    best = 0
    run = 0
    for day in range(1, len(prices)):
        change = prices[day] - prices[day - 1]
        run = max(0, run + change)  # below zero, buying today beats carrying on
        best = max(best, run)
    return best
