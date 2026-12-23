def max_profit(prices: list[int], fee: int) -> int:
    # Wrong on purpose: every rise between neighbouring days is counted as its own trade.
    total = 0
    for i in range(1, len(prices)):
        rise = prices[i] - prices[i - 1]
        gain = rise - fee
        if gain > 0:
            total += gain
    return total
