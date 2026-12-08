def max_profit(k: int, prices: list[int]) -> int:
    n = len(prices)
    best = 0

    def try_from(start: int, trades_left: int, total: int) -> None:
        nonlocal best
        best = max(best, total)
        if trades_left == 0:
            return
        for buy_day in range(start, n):
            for sell_day in range(buy_day + 1, n):
                if prices[sell_day] > prices[buy_day]:
                    try_from(sell_day + 1, trades_left - 1, total + prices[sell_day] - prices[buy_day])

    try_from(0, k, 0)
    return best
