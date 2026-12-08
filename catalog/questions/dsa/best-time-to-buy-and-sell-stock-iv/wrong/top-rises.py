def max_profit(k: int, prices: list[int]) -> int:
    # Wrong on purpose: adds up the k biggest day-to-day rises, as if each rise were its own trade.
    rises = sorted((max(0, prices[i + 1] - prices[i]) for i in range(len(prices) - 1)), reverse=True)
    return sum(rises[:k])
