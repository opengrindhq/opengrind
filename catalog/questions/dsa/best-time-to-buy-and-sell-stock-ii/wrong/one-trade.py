def max_profit(prices: list[int]) -> int:
    # Wrong on purpose: allows only one buy and one sell.
    best, low = 0, prices[0]
    for p in prices[1:]:
        low = min(low, p)
        best = max(best, p - low)
    return best
