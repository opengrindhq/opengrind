def max_profit(prices: list[int]) -> int:
    # A trade over several rising days earns the same as its day-to-day gains, so take every gain.
    return sum(max(0, b - a) for a, b in zip(prices, prices[1:]))
