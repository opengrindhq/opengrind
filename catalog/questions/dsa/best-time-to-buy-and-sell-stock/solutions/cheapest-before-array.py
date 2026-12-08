def max_profit(prices):
    n = len(prices)
    # cheapest[i] is the lowest price on any of days 0..i.
    cheapest = [0] * n
    cheapest[0] = prices[0]
    for i in range(1, n):
        cheapest[i] = min(cheapest[i - 1], prices[i])
    best = 0
    for sell in range(1, n):
        best = max(best, prices[sell] - cheapest[sell - 1])
    return best
