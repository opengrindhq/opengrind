def max_profit(prices: list[int]) -> int:
    # Wrong on purpose: only one trade is allowed, so a second trade is never considered.
    best = 0
    lowest = prices[0]
    for price in prices:
        lowest = min(lowest, price)
        best = max(best, price - lowest)
    return best
