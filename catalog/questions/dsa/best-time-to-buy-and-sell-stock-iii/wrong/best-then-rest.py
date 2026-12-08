def max_profit(prices: list[int]) -> int:
    # Wrong on purpose: takes the best single trade, then the best trade from the days outside it.
    def best_single(lo: int, hi: int):
        best, buy_at, sell_at, lowest_at = 0, 0, 0, lo
        for i in range(lo, hi):
            if prices[i] < prices[lowest_at]:
                lowest_at = i
            if prices[i] - prices[lowest_at] > best:
                best, buy_at, sell_at = prices[i] - prices[lowest_at], lowest_at, i
        return best, buy_at, sell_at

    first, buy_at, sell_at = best_single(0, len(prices))
    before, _, _ = best_single(0, buy_at + 1)
    after, _, _ = best_single(sell_at, len(prices))
    return first + max(before, after)
