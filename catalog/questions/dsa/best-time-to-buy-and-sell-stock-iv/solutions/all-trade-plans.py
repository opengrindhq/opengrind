def max_profit(k: int, prices: list[int]) -> int:
    n = len(prices)
    best = 0

    def try_from(start: int, trades_left: int, total: int) -> None:
        nonlocal best
        best = max(best, total)
        days_left = n - start
        if trades_left == 0 or days_left < 2:    # a trade needs two days
            return
        for buy_day in range(start, n):
            for sell_day in range(buy_day + 1, n):
                buy, sell = prices[buy_day], prices[sell_day]
                gain = sell - buy
                if gain > 0:
                    after = total + gain
                    try_from(sell_day + 1, trades_left - 1, after)

    try_from(0, k, 0)
    return best
