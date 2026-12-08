def max_spending(values: list[list[int]]) -> int:
    prices = sorted(v for row in values for v in row)
    return sum(price * day for day, price in enumerate(prices, 1))
