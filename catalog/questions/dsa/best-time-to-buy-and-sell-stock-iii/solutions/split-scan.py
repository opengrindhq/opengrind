def max_profit(prices: list[int]) -> int:
    def best_single_trade(lo: int, hi: int) -> int:
        # Best single trade among days lo to hi, both included.
        best = 0
        lowest = prices[lo]
        for i in range(lo, hi + 1):
            lowest = min(lowest, prices[i])
            best = max(best, prices[i] - lowest)
        return best

    best_total = 0
    for split in range(len(prices)):
        left = best_single_trade(0, split)
        right = best_single_trade(split, len(prices) - 1)
        best_total = max(best_total, left + right)
    return best_total
