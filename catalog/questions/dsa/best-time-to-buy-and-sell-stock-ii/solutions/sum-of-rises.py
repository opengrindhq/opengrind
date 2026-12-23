def max_profit(prices: list[int]) -> int:
    total = 0
    for day in range(1, len(prices)):
        yesterday = prices[day - 1]
        today = prices[day]
        change = today - yesterday
        if change > 0:  # hold a share that night only when the price rises
            total += change
    return total
