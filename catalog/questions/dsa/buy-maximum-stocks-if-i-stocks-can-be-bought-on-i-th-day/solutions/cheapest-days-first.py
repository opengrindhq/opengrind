def max_stocks(prices: list[int], amount: int) -> int:
    days = sorted((price, i + 1) for i, price in enumerate(prices))
    left = amount
    total = 0
    for price, day in days:
        affordable = left // price
        buy = min(day, affordable)
        cost = buy * price
        total += buy
        left -= cost
    return total
