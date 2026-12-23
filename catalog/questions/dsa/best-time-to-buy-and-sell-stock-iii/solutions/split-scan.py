def max_profit(prices: list[int]) -> int:
    def best_trade(first: int, last: int) -> tuple[int, int]:
        # The buy day and sell day of the best single trade among days first to last, both included.
        buy = sell = lowest = first
        for day in range(first, last + 1):
            if prices[day] < prices[lowest]:
                lowest = day
            if prices[day] - prices[lowest] > prices[sell] - prices[buy]:
                buy, sell = lowest, day
        return buy, sell

    best_total = 0
    for split in range(len(prices)):
        left_buy, left_sell = best_trade(0, split)
        right_buy, right_sell = best_trade(split, len(prices) - 1)
        left = prices[left_sell] - prices[left_buy]
        right = prices[right_sell] - prices[right_buy]
        total = left + right
        best_total = max(best_total, total)
    return best_total
