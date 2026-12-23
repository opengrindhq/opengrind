def max_profit(prices: list[int]) -> int:
    # Wrong on purpose: sells only when the price starts to fall, so a climb that reaches the last day is never sold.
    total = 0
    buy = prices[0]
    for day in range(1, len(prices)):
        if prices[day] < prices[day - 1]:
            total += prices[day - 1] - buy
            buy = prices[day]
    return total
