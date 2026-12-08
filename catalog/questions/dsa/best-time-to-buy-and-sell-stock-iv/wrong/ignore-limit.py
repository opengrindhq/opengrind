def max_profit(k: int, prices: list[int]) -> int:
    # Wrong on purpose: takes every rise and never looks at k.
    return sum(max(0, prices[i + 1] - prices[i]) for i in range(len(prices) - 1))
