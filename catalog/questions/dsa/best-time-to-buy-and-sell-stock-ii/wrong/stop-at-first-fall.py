def max_profit(prices: list[int]) -> int:
    # Wrong on purpose: stops counting at the first fall, as if the trading ended there.
    total = 0
    for i in range(1, len(prices)):
        if prices[i] < prices[i - 1]:
            break
        total += prices[i] - prices[i - 1]
    return total
