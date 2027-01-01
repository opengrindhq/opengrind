def max_stocks(prices: list[int], amount: int) -> int:
    # Wrong on purpose: spends the money in the order the days come, whatever they cost.
    left = amount
    total = 0
    for i, price in enumerate(prices):
        day = i + 1
        affordable = left // price
        buy = min(day, affordable)
        cost = buy * price
        total += buy
        left -= cost
    return total
