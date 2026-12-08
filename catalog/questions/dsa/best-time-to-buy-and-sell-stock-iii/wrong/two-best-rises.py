def max_profit(prices: list[int]) -> int:
    # Wrong on purpose: treats the two biggest single-day rises as the two trades.
    rises = sorted((later - earlier for earlier, later in zip(prices, prices[1:]) if later > earlier), reverse=True)
    return sum(rises[:2])
