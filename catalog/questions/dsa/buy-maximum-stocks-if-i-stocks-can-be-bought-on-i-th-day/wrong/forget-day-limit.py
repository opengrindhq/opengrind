def max_stocks(prices: list[int], amount: int) -> int:
    # Wrong on purpose: forgets the per-day limit and buys everything at the cheapest price.
    return amount // min(prices)
