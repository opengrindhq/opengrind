def max_stocks(prices: list[int], amount: int) -> int:
    days = sorted((p, i + 1) for i, p in enumerate(prices))
    total = 0
    for price, limit in days:
        buy = min(limit, amount // price)
        total += buy
        amount -= buy * price
    return total
