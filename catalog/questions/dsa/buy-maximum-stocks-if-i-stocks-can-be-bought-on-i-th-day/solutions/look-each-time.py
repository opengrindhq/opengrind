def max_stocks(prices: list[int], amount: int) -> int:
    unused = list(range(1, len(prices) + 1))
    left = amount
    total = 0
    while unused:
        day = min(unused, key=lambda d: prices[d - 1])
        price = prices[day - 1]
        if price > left:
            break
        unused.remove(day)
        affordable = left // price
        buy = min(day, affordable)
        cost = buy * price
        total += buy
        left -= cost
    return total
